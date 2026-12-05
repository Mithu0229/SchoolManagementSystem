using Microsoft.EntityFrameworkCore;

namespace SchoolManagementSystem.Application.School.Plots;

public record GetPlotPaymentSchemeListQuery(PagedRequest Request) : IHttpRequest;

public class GetPlotPaymentSchemeListQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotPaymentSchemeListQuery>
{
    public async Task<IResult> Handle(GetPlotPaymentSchemeListQuery request, CancellationToken cancellationToken)
    {
        var paged = request.Request ?? new PagedRequest();
        var query = unitOfWork.PlotPaymentSchemeRepository.GetAllNoneDeleted().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(paged.Search))
        {
            var search = paged.Search.Trim();
            query = query.Where(x => x.SchemeName.Contains(search));
        }
        var total = await query.CountAsync(cancellationToken);
        query = query.OrderByDescending(x => x.EffectiveFrom);
        if (paged.Page > 0 && paged.PageSize > 0) query = query.Skip((paged.Page - 1) * paged.PageSize).Take(paged.PageSize);
        var items = (await query.ToListAsync(cancellationToken)).Adapt<List<PlotPaymentSchemeResponse>>();
        return Result.Success(new PagedResult<PlotPaymentSchemeResponse> { Items = items, TotalRecord = total, Page = paged.Page, PageSize = paged.PageSize });
    }
}

public record GetPlotPaymentSchemeByIdQuery(Guid Id) : IHttpRequest;

public class GetPlotPaymentSchemeByIdQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotPaymentSchemeByIdQuery>
{
    public async Task<IResult> Handle(GetPlotPaymentSchemeByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.PlotPaymentSchemeRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
        if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
        return Result.Success(entity.Adapt<PlotPaymentSchemeResponse>());
    }
}

public record SavePlotPaymentSchemeCommand(PlotPaymentSchemeRequest Data, bool IsUpdate) : IHttpRequest;

public class SavePlotPaymentSchemeCommandHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<SavePlotPaymentSchemeCommand>
{
    public async Task<IResult> Handle(SavePlotPaymentSchemeCommand request, CancellationToken cancellationToken)
    {
        var data = request.Data;
        data.SchemeName = (data.SchemeName ?? "").Trim();
        data.EffectiveFrom = data.EffectiveFrom.Date;
        data.EffectiveTo = data.EffectiveTo?.Date;
        if (data.SchemeName.Length == 0) return Result.Fail(StatusCodes.Status400BadRequest, "Scheme name is required.");
        if (data.EffectiveTo < data.EffectiveFrom) return Result.Fail(StatusCodes.Status400BadRequest, "Effective To cannot be before Effective From.");
        var error = PlotRules.CheckTerms(data.BookingMoneyPerKatha, data.DownPaymentPercent, data.InstallmentMonths, data.SurchargePercent, data.ExtraYears);
        if (error is not null) return Result.Fail(StatusCodes.Status400BadRequest, error);
        var id = request.IsUpdate ? data.Id : Guid.Empty;
        var from = data.EffectiveFrom;
        var to = data.EffectiveTo ?? DateTime.MaxValue.Date;
        if (data.IsActive && await unitOfWork.PlotPaymentSchemeRepository.GetAllNoneDeleted().AnyAsync(x => x.Id != id && x.IsActive
                && x.EffectiveFrom <= to && (x.EffectiveTo == null || x.EffectiveTo >= from), cancellationToken))
            return Result.Fail(StatusCodes.Status409Conflict, "Another active scheme already covers part of this date range.");

        PlotPaymentScheme? entity;
        if (request.IsUpdate)
        {
            // Loaded through the tenant filter and tracked, so audit and tenant columns survive the update.
            entity = await unitOfWork.PlotPaymentSchemeRepository.GetSingleNoneDeletedAsync(x => x.Id == data.Id);
            if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
            data.Adapt(entity);
            await unitOfWork.PlotPaymentSchemeRepository.UpdateAsync(entity);
        }
        else
        {
            data.Id = Guid.Empty;
            entity = data.Adapt<PlotPaymentScheme>();
            await unitOfWork.PlotPaymentSchemeRepository.AddAsync(entity);
        }
        await unitOfWork.CommitAsync(cancellationToken);
        return Result.Success(entity.Adapt<PlotPaymentSchemeResponse>(), "Payment scheme " + (request.IsUpdate ? AlertMessage.UpdateMessage : AlertMessage.SaveMessage));
    }
}

public record DeletePlotPaymentSchemeCommand(Guid Id) : IHttpRequest;

public class DeletePlotPaymentSchemeCommandHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<DeletePlotPaymentSchemeCommand>
{
    public async Task<IResult> Handle(DeletePlotPaymentSchemeCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.PlotPaymentSchemeRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
        if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
        if (!await unitOfWork.PlotPaymentSchemeRepository.InstantDeleteWithDeactivate(entity))
            return Result.Fail(StatusCodes.Status500InternalServerError, AlertMessage.OperationFailed);
        return Result.Success("Payment scheme " + AlertMessage.DeleteMessage);
    }
}

public record ResolvePlotPaymentSchemeQuery(DateTime SaleDate) : IHttpRequest;

public class ResolvePlotPaymentSchemeQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<ResolvePlotPaymentSchemeQuery>
{
    /// <summary>The active scheme covering the sale date, or no data when none does.</summary>
    public async Task<IResult> Handle(ResolvePlotPaymentSchemeQuery request, CancellationToken cancellationToken)
    {
        var date = request.SaleDate.Date;
        var scheme = await unitOfWork.PlotPaymentSchemeRepository.GetAllNoneDeleted().AsNoTracking()
            .Where(x => x.IsActive && x.EffectiveFrom <= date && (x.EffectiveTo == null || x.EffectiveTo >= date))
            .OrderByDescending(x => x.EffectiveFrom)
            .FirstOrDefaultAsync(cancellationToken);
        return Result.Success(scheme?.Adapt<PlotPaymentSchemeResponse>());
    }
}
