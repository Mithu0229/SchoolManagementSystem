using Microsoft.EntityFrameworkCore;

namespace SchoolManagementSystem.Application.School.Plots;

public record GetPlotListQuery(PagedRequest Request) : IHttpRequest;

public class GetPlotListQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotListQuery>
{
    public async Task<IResult> Handle(GetPlotListQuery request, CancellationToken cancellationToken)
    {
        var paged = request.Request ?? new PagedRequest();
        var query = unitOfWork.PlotRepository.GetAllNoneDeleted().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(paged.Search))
        {
            var search = paged.Search.Trim();
            query = query.Where(x => x.ProjectName.Contains(search) || x.PlotNo.Contains(search) || x.BlockName!.Contains(search));
        }
        var bookings = unitOfWork.PlotBookingRepository.GetAllNoneDeleted();
        var total = await query.CountAsync(cancellationToken);
        query = query.OrderBy(x => x.ProjectName).ThenBy(x => x.BlockName).ThenBy(x => x.PlotNo);
        if (paged.Page > 0 && paged.PageSize > 0) query = query.Skip((paged.Page - 1) * paged.PageSize).Take(paged.PageSize);
        var items = await query.Select(x => new PlotResponse
        {
            Id = x.Id, ProjectName = x.ProjectName, BlockName = x.BlockName, PlotNo = x.PlotNo,
            Katha = x.Katha, RatePerKatha = x.RatePerKatha, IsActive = x.IsActive,
            IsBooked = bookings.Any(b => b.PlotId == x.Id)
        }).ToListAsync(cancellationToken);
        return Result.Success(new PagedResult<PlotResponse> { Items = items, TotalRecord = total, Page = paged.Page, PageSize = paged.PageSize });
    }
}

public record GetPlotByIdQuery(Guid Id) : IHttpRequest;

public class GetPlotByIdQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotByIdQuery>
{
    public async Task<IResult> Handle(GetPlotByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.PlotRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
        if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
        return Result.Success(entity.Adapt<PlotResponse>());
    }
}

public record SavePlotCommand(PlotRequest Data, bool IsUpdate) : IHttpRequest;

public class SavePlotCommandHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<SavePlotCommand>
{
    public async Task<IResult> Handle(SavePlotCommand request, CancellationToken cancellationToken)
    {
        var data = request.Data;
        data.ProjectName = (data.ProjectName ?? "").Trim();
        data.BlockName = PlotRules.Clean(data.BlockName);
        data.PlotNo = (data.PlotNo ?? "").Trim();
        if (data.ProjectName.Length == 0 || data.PlotNo.Length == 0) return Result.Fail(StatusCodes.Status400BadRequest, "Project name and plot number are required.");
        if (data.Katha <= 0 || data.RatePerKatha <= 0) return Result.Fail(StatusCodes.Status400BadRequest, "Katha and rate must be greater than zero.");
        var id = request.IsUpdate ? data.Id : Guid.Empty;
        var project = data.ProjectName;
        var block = data.BlockName;
        var plotNo = data.PlotNo;
        if (await unitOfWork.PlotRepository.GetAllNoneDeleted().AnyAsync(x => x.Id != id && x.ProjectName == project && x.BlockName == block && x.PlotNo == plotNo, cancellationToken))
            return Result.Fail(StatusCodes.Status409Conflict, "This plot already exists.");

        Plot? entity;
        if (request.IsUpdate)
        {
            // Loaded through the tenant filter and tracked, so audit and tenant columns survive the update.
            entity = await unitOfWork.PlotRepository.GetSingleNoneDeletedAsync(x => x.Id == data.Id);
            if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
            data.Adapt(entity);
            await unitOfWork.PlotRepository.UpdateAsync(entity);
        }
        else
        {
            data.Id = Guid.Empty;
            entity = data.Adapt<Plot>();
            await unitOfWork.PlotRepository.AddAsync(entity);
        }
        await unitOfWork.CommitAsync(cancellationToken);
        return Result.Success(entity.Adapt<PlotResponse>(), "Plot " + (request.IsUpdate ? AlertMessage.UpdateMessage : AlertMessage.SaveMessage));
    }
}

public record DeletePlotCommand(Guid Id) : IHttpRequest;

public class DeletePlotCommandHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<DeletePlotCommand>
{
    public async Task<IResult> Handle(DeletePlotCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.PlotRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
        if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
        if (await unitOfWork.PlotBookingRepository.GetAllNoneDeleted().AnyAsync(x => x.PlotId == entity.Id, cancellationToken))
            return Result.Fail(StatusCodes.Status409Conflict, "This plot is booked and cannot be deleted.");
        if (!await unitOfWork.PlotRepository.InstantDeleteWithDeactivate(entity))
            return Result.Fail(StatusCodes.Status500InternalServerError, AlertMessage.OperationFailed);
        return Result.Success("Plot " + AlertMessage.DeleteMessage);
    }
}

/// <param name="IncludeId">The plot already on the booking being edited.</param>
public record GetPlotDropdownQuery(Guid? IncludeId) : IHttpRequest;

public class GetPlotDropdownQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotDropdownQuery>
{
    public async Task<IResult> Handle(GetPlotDropdownQuery request, CancellationToken cancellationToken)
    {
        var bookings = unitOfWork.PlotBookingRepository.GetAllNoneDeleted();
        var plots = await unitOfWork.PlotRepository.GetAllNoneDeleted().AsNoTracking()
            .Where(x => x.Id == request.IncludeId || (x.IsActive && !bookings.Any(b => b.PlotId == x.Id)))
            .OrderBy(x => x.ProjectName).ThenBy(x => x.BlockName).ThenBy(x => x.PlotNo)
            .ToListAsync(cancellationToken);
        return Result.Success(plots.Select(x => new PlotDropdownResponse
        {
            Id = x.Id, Name = PlotRules.PlotName(x.ProjectName, x.BlockName, x.PlotNo), Katha = x.Katha, RatePerKatha = x.RatePerKatha
        }).ToList());
    }
}
