using Microsoft.EntityFrameworkCore;

namespace SchoolManagementSystem.Application.School.Plots;

internal static class PlotMapping
{
    public static PlotBookingResponse ToResponse(PlotBooking booking)
    {
        var response = booking.Adapt<PlotBookingResponse>();
        response.PlotName = booking.Plot is null ? "" : PlotRules.PlotName(booking.Plot.ProjectName, booking.Plot.BlockName, booking.Plot.PlotNo);
        response.TotalValue = booking.Katha * booking.RatePerKatha;
        return response;
    }
}

public record GetPlotBookingListQuery(PagedRequest Request) : IHttpRequest;

public class GetPlotBookingListQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotBookingListQuery>
{
    public async Task<IResult> Handle(GetPlotBookingListQuery request, CancellationToken cancellationToken)
    {
        var paged = request.Request ?? new PagedRequest();
        var query = unitOfWork.PlotBookingRepository.GetAllNoneDeleted().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(paged.Search))
        {
            var search = paged.Search.Trim();
            query = query.Where(x => x.ErcId.Contains(search) || x.CustomerName.Contains(search) || x.Mobile!.Contains(search));
        }
        var total = await query.CountAsync(cancellationToken);
        query = query.OrderByDescending(x => x.SaleDate).ThenBy(x => x.ErcId);
        if (paged.Page > 0 && paged.PageSize > 0) query = query.Skip((paged.Page - 1) * paged.PageSize).Take(paged.PageSize);
        var items = (await query.Include(x => x.Plot).ToListAsync(cancellationToken)).Select(PlotMapping.ToResponse).ToList();
        return Result.Success(new PagedResult<PlotBookingResponse> { Items = items, TotalRecord = total, Page = paged.Page, PageSize = paged.PageSize });
    }
}

public record GetPlotBookingByIdQuery(Guid Id) : IHttpRequest;

public class GetPlotBookingByIdQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotBookingByIdQuery>
{
    public async Task<IResult> Handle(GetPlotBookingByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.PlotBookingRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
        if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
        return Result.Success(PlotMapping.ToResponse(entity));
    }
}

public record SavePlotBookingCommand(PlotBookingRequest Data, bool IsUpdate) : IHttpRequest;

public class SavePlotBookingCommandHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<SavePlotBookingCommand>
{
    public async Task<IResult> Handle(SavePlotBookingCommand request, CancellationToken cancellationToken)
    {
        var data = request.Data;
        data.ErcId = (data.ErcId ?? "").Trim();
        data.CustomerName = (data.CustomerName ?? "").Trim();
        data.Mobile = PlotRules.Clean(data.Mobile);
        data.Address = PlotRules.Clean(data.Address);
        data.SaleDate = data.SaleDate.Date;
        if (data.ErcId.Length == 0 || data.CustomerName.Length == 0) return Result.Fail(StatusCodes.Status400BadRequest, "ERC ID and customer name are required.");
        if (data.SaleDate.Year < 1990) return Result.Fail(StatusCodes.Status400BadRequest, "Sale date is required.");
        if (data.Katha <= 0 || data.RatePerKatha <= 0) return Result.Fail(StatusCodes.Status400BadRequest, "Katha and rate must be greater than zero.");
        var error = PlotRules.CheckTerms(data.BookingMoneyPerKatha, data.DownPaymentPercent, data.InstallmentMonths, data.SurchargePercent, data.ExtraYears);
        if (error is not null) return Result.Fail(StatusCodes.Status400BadRequest, error);
        var total = data.Katha * data.RatePerKatha;
        if (data.Katha * data.BookingMoneyPerKatha + total * data.DownPaymentPercent / 100 > total)
            return Result.Fail(StatusCodes.Status400BadRequest, "Booking money plus down payment cannot exceed the total value.");
        var id = request.IsUpdate ? data.Id : Guid.Empty;
        var plotId = data.PlotId;
        var ercId = data.ErcId;
        // Tenant-filtered lookup: another tenant's plot id is simply not found.
        if (await unitOfWork.PlotRepository.GetSingleNoneDeletedAsync(x => x.Id == plotId) is null)
            return Result.Fail(StatusCodes.Status400BadRequest, "Select a valid plot.");
        if (await unitOfWork.PlotBookingRepository.GetAllNoneDeleted().AnyAsync(x => x.Id != id && x.ErcId == ercId, cancellationToken))
            return Result.Fail(StatusCodes.Status409Conflict, "This ERC ID is already used.");
        if (await unitOfWork.PlotBookingRepository.GetAllNoneDeleted().AnyAsync(x => x.Id != id && x.PlotId == plotId, cancellationToken))
            return Result.Fail(StatusCodes.Status409Conflict, "This plot is already booked.");

        PlotBooking? entity;
        if (request.IsUpdate)
        {
            // Loaded through the tenant filter and tracked, so audit and tenant columns survive the update.
            entity = await unitOfWork.PlotBookingRepository.GetSingleNoneDeletedAsync(x => x.Id == data.Id);
            if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
            data.Adapt(entity);
            await unitOfWork.PlotBookingRepository.UpdateAsync(entity);
        }
        else
        {
            data.Id = Guid.Empty;
            entity = data.Adapt<PlotBooking>();
            await unitOfWork.PlotBookingRepository.AddAsync(entity);
        }
        await unitOfWork.CommitAsync(cancellationToken);
        return Result.Success(entity.Adapt<PlotBookingResponse>(), "Booking " + (request.IsUpdate ? AlertMessage.UpdateMessage : AlertMessage.SaveMessage));
    }
}

public record DeletePlotBookingCommand(Guid Id) : IHttpRequest;

public class DeletePlotBookingCommandHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<DeletePlotBookingCommand>
{
    public async Task<IResult> Handle(DeletePlotBookingCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.PlotBookingRepository.GetSingleNoneDeletedAsync(x => x.Id == request.Id);
        if (entity is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);
        if (await unitOfWork.PlotCollectionRepository.GetAllNoneDeleted().AnyAsync(x => x.PlotBookingId == entity.Id, cancellationToken))
            return Result.Fail(StatusCodes.Status409Conflict, "This booking has money receipts and cannot be deleted.");
        if (!await unitOfWork.PlotBookingRepository.InstantDeleteWithDeactivate(entity))
            return Result.Fail(StatusCodes.Status500InternalServerError, AlertMessage.OperationFailed);
        return Result.Success("Booking " + AlertMessage.DeleteMessage);
    }
}

public record GetPlotBookingDropdownQuery : IHttpRequest;

public class GetPlotBookingDropdownQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotBookingDropdownQuery>
{
    public async Task<IResult> Handle(GetPlotBookingDropdownQuery request, CancellationToken cancellationToken)
    {
        var items = await unitOfWork.PlotBookingRepository.GetAllNoneDeleted().AsNoTracking()
            .OrderBy(x => x.ErcId)
            .Select(x => new DropdownModel { Id = x.Id, Name = x.ErcId + " - " + x.CustomerName })
            .ToListAsync(cancellationToken);
        return Result.Success(items);
    }
}

public record GetPlotStatementQuery(Guid BookingId) : IHttpRequest;

public class GetPlotStatementQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetPlotStatementQuery>
{
    public async Task<IResult> Handle(GetPlotStatementQuery request, CancellationToken cancellationToken)
    {
        var booking = await unitOfWork.PlotBookingRepository.GetAllNoneDeleted().AsNoTracking()
            .Include(x => x.Plot)
            .FirstOrDefaultAsync(x => x.Id == request.BookingId, cancellationToken);
        if (booking is null) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);

        var receipts = await unitOfWork.PlotCollectionRepository.GetAllNoneDeleted().AsNoTracking()
            .Where(x => x.PlotBookingId == booking.Id)
            .OrderBy(x => x.ReceiptDate).ThenBy(x => x.ReceiptNo)
            .ToListAsync(cancellationToken);

        var credit = PlotCreditCalculator.Calculate(new PlotCreditInput(
            booking.Katha, booking.RatePerKatha, booking.BookingMoneyPerKatha, booking.DownPaymentPercent,
            booking.InstallmentMonths, booking.SurchargePercent, booking.ExtraYears, booking.SaleDate,
            receipts.Select(x => new PlotReceipt(x.ReceiptDate, x.Amount)).ToList()), DateTime.Today);

        var running = 0m;
        var ledger = receipts.Select(x =>
        {
            running += x.Amount;
            return new PlotLedgerLine
            {
                ReceiptNo = x.ReceiptNo, ReceiptDate = x.ReceiptDate, PaymentMode = x.PaymentMode, Remarks = x.Remarks,
                Amount = x.Amount, TotalReceived = running, Balance = credit.TotalValue - running
            };
        }).ToList();

        return Result.Success(new PlotStatementResponse { Booking = PlotMapping.ToResponse(booking), Credit = credit, Ledger = ledger });
    }
}
