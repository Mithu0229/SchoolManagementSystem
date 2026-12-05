using Microsoft.EntityFrameworkCore;

namespace SchoolManagementSystem.Application.School.Plots;

public record GetPlotCollectionListQuery(PagedRequest Request) : IHttpRequest;

public class GetPlotCollectionListQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotCollectionListQuery>
{
    public async Task<IResult> Handle(GetPlotCollectionListQuery request, CancellationToken cancellationToken)
    {
        var paged = request.Request ?? new PagedRequest();
        var query = unitOfWork.PlotCollectionRepository.GetAllNoneDeleted().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(paged.Search))
        {
            var search = paged.Search.Trim();
            query = query.Where(x => x.ReceiptNo.Contains(search) || x.PlotBooking!.ErcId.Contains(search) || x.PlotBooking.CustomerName.Contains(search));
        }
        var total = await query.CountAsync(cancellationToken);
        query = query.OrderByDescending(x => x.ReceiptDate).ThenByDescending(x => x.ReceiptNo);
        if (paged.Page > 0 && paged.PageSize > 0) query = query.Skip((paged.Page - 1) * paged.PageSize).Take(paged.PageSize);
        var items = await query.Select(x => new PlotCollectionResponse
        {
            Id = x.Id, PlotBookingId = x.PlotBookingId, ReceiptNo = x.ReceiptNo, ReceiptDate = x.ReceiptDate,
            Amount = x.Amount, PaymentMode = x.PaymentMode, Remarks = x.Remarks, IsActive = x.IsActive,
            ErcId = x.PlotBooking!.ErcId, CustomerName = x.PlotBooking.CustomerName
        }).ToListAsync(cancellationToken);
        return Result.Success(new PagedResult<PlotCollectionResponse> { Items = items, TotalRecord = total, Page = paged.Page, PageSize = paged.PageSize });
    }
}

public record GetPlotCollectionByIdQuery(Guid Id) : IHttpRequest;

public class GetPlotCollectionByIdQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotCollectionByIdQuery>
{
    public async Task<IResult> Handle(GetPlotCollectionByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.PlotCollectionRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
        if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
        return Result.Success(entity.Adapt<PlotCollectionResponse>());
    }
}

public record SavePlotCollectionCommand(PlotCollectionRequest Data, bool IsUpdate) : IHttpRequest;

public class SavePlotCollectionCommandHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<SavePlotCollectionCommand>
{
    public async Task<IResult> Handle(SavePlotCollectionCommand request, CancellationToken cancellationToken)
    {
        var data = request.Data;
        data.ReceiptNo = (data.ReceiptNo ?? "").Trim();
        data.PaymentMode = PlotRules.Clean(data.PaymentMode);
        data.Remarks = PlotRules.Clean(data.Remarks);
        data.ReceiptDate = data.ReceiptDate.Date;
        if (data.ReceiptNo.Length == 0) return Result.Fail(StatusCodes.Status400BadRequest, "Receipt number is required.");
        if (data.ReceiptDate.Year < 1990) return Result.Fail(StatusCodes.Status400BadRequest, "Receipt date is required.");
        if (data.Amount <= 0) return Result.Fail(StatusCodes.Status400BadRequest, "Amount must be greater than zero.");
        var id = request.IsUpdate ? data.Id : Guid.Empty;
        var bookingId = data.PlotBookingId;
        var receiptNo = data.ReceiptNo;
        if (await unitOfWork.PlotBookingRepository.GetSingleNoneDeletedAsync(x => x.Id == bookingId) is null)
            return Result.Fail(StatusCodes.Status400BadRequest, "Select a valid booking.");
        if (await unitOfWork.PlotCollectionRepository.GetAllNoneDeleted().AnyAsync(x => x.Id != id && x.ReceiptNo == receiptNo, cancellationToken))
            return Result.Fail(StatusCodes.Status409Conflict, "This receipt number is already used.");

        PlotCollection? entity;
        if (request.IsUpdate)
        {
            // Loaded through the tenant filter and tracked, so audit and tenant columns survive the update.
            entity = await unitOfWork.PlotCollectionRepository.GetSingleNoneDeletedAsync(x => x.Id == data.Id);
            if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
            data.Adapt(entity);
            await unitOfWork.PlotCollectionRepository.UpdateAsync(entity);
        }
        else
        {
            data.Id = Guid.Empty;
            entity = data.Adapt<PlotCollection>();
            await unitOfWork.PlotCollectionRepository.AddAsync(entity);
        }
        await unitOfWork.CommitAsync(cancellationToken);
        return Result.Success(entity.Adapt<PlotCollectionResponse>(), "Receipt " + (request.IsUpdate ? AlertMessage.UpdateMessage : AlertMessage.SaveMessage));
    }
}

public record DeletePlotCollectionCommand(Guid Id) : IHttpRequest;

public class DeletePlotCollectionCommandHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<DeletePlotCollectionCommand>
{
    public async Task<IResult> Handle(DeletePlotCollectionCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.PlotCollectionRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
        if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
        if (!await unitOfWork.PlotCollectionRepository.InstantDeleteWithDeactivate(entity))
            return Result.Fail(StatusCodes.Status500InternalServerError, AlertMessage.OperationFailed);
        return Result.Success("Receipt " + AlertMessage.DeleteMessage);
    }
}
