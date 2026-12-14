using System.Globalization;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.School.Plots.Erp;

namespace SchoolManagementSystem.Application.School.Plots;

public class ErpSyncResult
{
    public int PlotsAdded { get; set; }
    public int PlotsUpdated { get; set; }
    public int PlotsRemoved { get; set; }
    public int SummariesAdded { get; set; }
    public int SummariesUpdated { get; set; }
    public int SummariesRemoved { get; set; }
    public int LedgerLinesAdded { get; set; }
    public int LedgerLinesUpdated { get; set; }
    public int LedgerLinesRemoved { get; set; }
    public List<string> Skipped { get; set; } = new();
}

public class ErpCustomerOption
{
    /// <summary>The ERP customer id.</summary>
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
}

/// <summary>
/// Copies the three ERP APIs into ERP_CustomerPlots, ERP_LedgerSummaries and ERP_LedgerLines.
/// Rows are matched on the ERP's own key and updated in place, so a sync never stores a row twice;
/// rows the ERP no longer returns are removed. An empty or failed ERP answer removes nothing.
/// </summary>
public record SyncErpDataCommand : IHttpRequest;

public class SyncErpDataCommandHandler(IUnitOfWork unitOfWork, IErpClient erp) : IHttpRequestHandler<SyncErpDataCommand>
{
    private static readonly DateTime LedgerFrom = new(2000, 1, 1);

    public async Task<IResult> Handle(SyncErpDataCommand request, CancellationToken cancellationToken)
    {
        List<ErpSummaryRow> summaries;
        List<ErpPlotRow> plots;
        try
        {
            summaries = await erp.GetLedgerSummaryAsync(cancellationToken);
            plots = await erp.GetCustomerPlotsAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is ErpException or HttpRequestException or TaskCanceledException)
        {
            return Result.Fail(StatusCodes.Status502BadGateway, "Could not read from the ERP: " + ex.Message);
        }

        var now = DateTime.UtcNow;
        var result = new ErpSyncResult();
        await SyncPlotsAsync(plots, now, result, cancellationToken);
        await SyncSummariesAsync(summaries, now, result, cancellationToken);

        var customerIds = summaries.Select(x => x.CustomerId).Concat(plots.Select(x => x.CustomerId))
            .Where(x => x > 0).Distinct().OrderBy(x => x).ToList();
        var lines = await unitOfWork.ErpLedgerLineRepository.GetAllNoneDeleted().ToListAsync(cancellationToken);
        var linesByCustomer = lines.GroupBy(x => x.CustomerId).ToDictionary(g => g.Key, g => g.ToList());
        foreach (var customerId in customerIds)
        {
            List<ErpLedgerRow> ledger;
            try
            {
                ledger = await erp.GetCustomerLedgerAsync(customerId, LedgerFrom, DateTime.Today, cancellationToken);
            }
            catch (Exception ex) when (ex is ErpException or HttpRequestException or TaskCanceledException)
            {
                // Keep what is stored for this customer; it is refreshed on the next sync.
                result.Skipped.Add($"Customer {customerId}: ledger not read ({ex.Message})");
                continue;
            }
            linesByCustomer.TryGetValue(customerId, out var existing);
            await SyncLedgerAsync(customerId, ledger, existing ?? new(), now, result);
        }

        await unitOfWork.CommitAsync(cancellationToken);
        return Result.Success(result,
            $"ERP sync done. Plots +{result.PlotsAdded}/~{result.PlotsUpdated}/-{result.PlotsRemoved}, " +
            $"customers +{result.SummariesAdded}/~{result.SummariesUpdated}/-{result.SummariesRemoved}, " +
            $"ledger lines +{result.LedgerLinesAdded}/~{result.LedgerLinesUpdated}/-{result.LedgerLinesRemoved}.");
    }

    private async Task SyncPlotsAsync(List<ErpPlotRow> rows, DateTime now, ErpSyncResult result, CancellationToken cancellationToken)
    {
        var existing = (await unitOfWork.ErpCustomerPlotRepository.GetAllNoneDeleted().ToListAsync(cancellationToken))
            .GroupBy(x => x.ErpKey).ToDictionary(g => g.Key, g => g.First());
        var seen = new HashSet<string>();
        foreach (var row in rows)
        {
            var key = ErpText.Cut(ErpText.ValidId(row.Id) ?? $"c{row.CustomerId}:{row.PlotNumber}:{row.PlotName}", 200)!;
            if (!seen.Add(key)) continue;
            if (existing.TryGetValue(key, out var entity))
            {
                await unitOfWork.ErpCustomerPlotRepository.UpdateAsync(entity);
                result.PlotsUpdated++;
            }
            else
            {
                entity = new ErpCustomerPlot { Id = Guid.NewGuid(), ErpKey = key, IsActive = true };
                await unitOfWork.ErpCustomerPlotRepository.AddAsync(entity);
                result.PlotsAdded++;
            }
            entity.CustomerId = row.CustomerId;
            entity.PlotOwner = ErpText.Cut(row.PlotOwner, 200);
            entity.ProjectName = ErpText.Cut(row.ProjectName, 200);
            entity.PlotName = ErpText.Cut(row.PlotName, 200);
            entity.PlotNumber = ErpText.Cut(row.PlotNumber, 100);
            entity.FileNo = ErpText.Cut(row.FileNo, 50);
            entity.Road = ErpText.Cut(row.Road, 100);
            entity.Block = ErpText.Cut(row.Block, 50);
            entity.PlotSize = row.PlotSize;
            entity.Facing = ErpText.Cut(row.Facing, 50);
            entity.PerKathaPrice = row.PerKathaPrice;
            entity.TotalPrice = row.TotalPrice;
            entity.BookingMoney = row.BookingMoney;
            entity.DownPayment = row.DownPayment;
            entity.SaleStatus = ErpText.Cut(row.SaleStatus, 50);
            entity.RawJson = row.RawJson;
            entity.LastSyncedAt = now;
        }
        if (rows.Count == 0) return;
        foreach (var stale in existing.Values.Where(x => !seen.Contains(x.ErpKey)))
        {
            await unitOfWork.ErpCustomerPlotRepository.DeleteAsync(stale, true);
            result.PlotsRemoved++;
        }
    }

    private async Task SyncSummariesAsync(List<ErpSummaryRow> rows, DateTime now, ErpSyncResult result, CancellationToken cancellationToken)
    {
        var existing = (await unitOfWork.ErpLedgerSummaryRepository.GetAllNoneDeleted().ToListAsync(cancellationToken))
            .GroupBy(x => x.CustomerId).ToDictionary(g => g.Key, g => g.First());
        var seen = new HashSet<long>();
        foreach (var row in rows.Where(x => x.CustomerId > 0))
        {
            if (!seen.Add(row.CustomerId)) continue;
            if (existing.TryGetValue(row.CustomerId, out var entity))
            {
                await unitOfWork.ErpLedgerSummaryRepository.UpdateAsync(entity);
                result.SummariesUpdated++;
            }
            else
            {
                entity = new ErpLedgerSummary { Id = Guid.NewGuid(), CustomerId = row.CustomerId, IsActive = true };
                await unitOfWork.ErpLedgerSummaryRepository.AddAsync(entity);
                result.SummariesAdded++;
            }
            entity.CustomerName = ErpText.Cut(row.CustomerName, 200);
            entity.ProjectName = ErpText.Cut(row.ProjectName, 200);
            entity.FileNo = ErpText.Cut(row.FileNo, 50);
            entity.PlotNumber = ErpText.Cut(row.PlotNumber, 100);
            entity.Block = ErpText.Cut(row.Block, 50);
            entity.Phone = ErpText.Cut(row.Phone, 50);
            entity.RefName = ErpText.Cut(row.RefName, 200);
            entity.FirstPayDate = row.FirstPayDate;
            entity.LastPayDate = row.LastPayDate;
            entity.Installment = row.Installment;
            entity.PlotSize = row.PlotSize;
            entity.TotalBill = row.TotalBill;
            entity.TotalReceive = row.TotalReceive;
            entity.TotalDue = row.TotalDue;
            entity.RawJson = row.RawJson;
            entity.LastSyncedAt = now;
        }
        if (seen.Count == 0) return;
        foreach (var stale in existing.Values.Where(x => !seen.Contains(x.CustomerId)))
        {
            await unitOfWork.ErpLedgerSummaryRepository.DeleteAsync(stale, true);
            result.SummariesRemoved++;
        }
    }

    private async Task SyncLedgerAsync(long customerId, List<ErpLedgerRow> rows, List<ErpLedgerLine> existingLines, DateTime now, ErpSyncResult result)
    {
        var existing = existingLines.GroupBy(x => x.ErpKey).ToDictionary(g => g.Key, g => g.First());
        var seen = new HashSet<string>();
        var occurrences = new Dictionary<string, int>();
        foreach (var row in rows)
        {
            var key = LineKey(row, occurrences);
            if (!seen.Add(key)) continue;
            if (existing.TryGetValue(key, out var entity))
            {
                await unitOfWork.ErpLedgerLineRepository.UpdateAsync(entity);
                result.LedgerLinesUpdated++;
            }
            else
            {
                entity = new ErpLedgerLine { Id = Guid.NewGuid(), CustomerId = customerId, ErpKey = key, IsActive = true };
                await unitOfWork.ErpLedgerLineRepository.AddAsync(entity);
                result.LedgerLinesAdded++;
            }
            entity.EntryDate = row.EntryDate;
            entity.Remarks = ErpText.Cut(row.Remarks, 500);
            entity.PaymentType = ErpText.Cut(row.PaymentType, 50);
            entity.LedgerType = ErpText.Cut(row.LedgerType, 50);
            entity.MemoNo = ErpText.Cut(row.MemoNo, 50);
            entity.VoucherCode = ErpText.Cut(row.VoucherCode, 100);
            entity.DebitAmount = row.DebitAmount;
            entity.CreditAmount = row.CreditAmount;
            entity.Address = ErpText.Cut(row.Address, 300);
            entity.RawJson = row.RawJson;
            entity.LastSyncedAt = now;
        }
        if (rows.Count == 0) return;
        foreach (var stale in existing.Values.Where(x => !seen.Contains(x.ErpKey)))
        {
            await unitOfWork.ErpLedgerLineRepository.DeleteAsync(stale, true);
            result.LedgerLinesRemoved++;
        }
    }

    /// <summary>
    /// The ERP row id when there is one. Otherwise the row's own values, numbered when the same
    /// values repeat, so two identical payments on one day are both kept and a re-sync matches them again.
    /// </summary>
    private static string LineKey(ErpLedgerRow row, Dictionary<string, int> occurrences)
    {
        var id = ErpText.ValidId(row.Id);
        if (id is not null) return ErpText.Cut("id:" + id, 200)!;
        var values = string.Join("|",
            row.EntryDate?.ToString("yyyyMMdd") ?? "",
            row.VoucherCode ?? "",
            row.MemoNo ?? "",
            row.DebitAmount.ToString("0.00", CultureInfo.InvariantCulture),
            row.CreditAmount.ToString("0.00", CultureInfo.InvariantCulture));
        occurrences[values] = occurrences.GetValueOrDefault(values) + 1;
        return ErpText.Cut($"k:{values}#{occurrences[values]}", 200)!;
    }
}

internal static class ErpText
{
    public static string? ValidId(string? id) => string.IsNullOrWhiteSpace(id) || id.Trim() == "0" ? null : id.Trim();

    public static string? Cut(string? value, int max)
    {
        value = PlotRules.Clean(value);
        return value is null || value.Length <= max ? value : value[..max];
    }
}

/// <summary>ERP customers for the statement screens, from ERP_LedgerSummaries.</summary>
public record GetErpCustomerDropdownQuery : IHttpRequest;

public class GetErpCustomerDropdownQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetErpCustomerDropdownQuery>
{
    public async Task<IResult> Handle(GetErpCustomerDropdownQuery request, CancellationToken cancellationToken)
    {
        var rows = await unitOfWork.ErpLedgerSummaryRepository.GetAllNoneDeleted().AsNoTracking()
            .Select(x => new { x.CustomerId, x.FileNo, x.CustomerName })
            .ToListAsync(cancellationToken);
        var items = rows
            .OrderBy(x => int.TryParse(x.FileNo, out var n) ? n : int.MaxValue).ThenBy(x => x.FileNo)
            .Select(x => new ErpCustomerOption { Id = x.CustomerId.ToString(), Name = $"{x.FileNo ?? "-"} - {x.CustomerName}" })
            .ToList();
        return Result.Success(items);
    }
}

/// <summary>Credit realization and ledger for one ERP customer, from the three ERP_ tables.</summary>
public record GetErpPlotStatementQuery(long CustomerId) : IHttpRequest;

public class GetErpPlotStatementQueryHandler(IUnitOfWork unitOfWork) : IHttpRequestHandler<GetErpPlotStatementQuery>
{
    public async Task<IResult> Handle(GetErpPlotStatementQuery request, CancellationToken cancellationToken)
    {
        var customerId = request.CustomerId;
        var summary = await unitOfWork.ErpLedgerSummaryRepository.GetAllNoneDeleted().AsNoTracking()
            .FirstOrDefaultAsync(x => x.CustomerId == customerId, cancellationToken);
        var plots = await unitOfWork.ErpCustomerPlotRepository.GetAllNoneDeleted().AsNoTracking()
            .Where(x => x.CustomerId == customerId).OrderBy(x => x.PlotNumber).ToListAsync(cancellationToken);
        var lines = await unitOfWork.ErpLedgerLineRepository.GetAllNoneDeleted().AsNoTracking()
            .Where(x => x.CustomerId == customerId).ToListAsync(cancellationToken);
        if (summary is null && plots.Count == 0) return Result.Fail(StatusCodes.Status404NotFound, AlertMessage.NotFoundMessage);

        // The ERP lists a customer's plots in one row ("108,113"); several rows are added together.
        var katha = plots.Sum(x => x.PlotSize);
        if (katha <= 0) katha = summary?.PlotSize ?? 0;
        var total = plots.Sum(x => x.TotalPrice);
        if (total <= 0) total = summary?.TotalBill ?? 0;
        if (total <= 0 && katha > 0) total = katha * plots.Select(x => x.PerKathaPrice).FirstOrDefault();
        var months = summary?.Installment ?? 0;
        var payments = lines.Where(x => x.CreditAmount > 0 && x.EntryDate.HasValue)
            .OrderBy(x => x.EntryDate).ThenBy(x => x.VoucherCode).ToList();
        var saleDate = summary?.FirstPayDate ?? payments.Select(x => x.EntryDate).Min();

        if (katha <= 0 || total <= 0) return Result.Fail(StatusCodes.Status400BadRequest, "The ERP has no plot size or price for this customer.");
        if (months < 1 || months > 600) return Result.Fail(StatusCodes.Status400BadRequest, $"The ERP installment count ({months}) for this customer is not usable.");
        if (saleDate is null) return Result.Fail(StatusCodes.Status400BadRequest, "The ERP has no sale or first payment date for this customer.");

        var bookingMoney = plots.Sum(x => x.BookingMoney);
        var downPayment = plots.Sum(x => x.DownPayment);
        if (bookingMoney + downPayment > total) { bookingMoney = 0; downPayment = 0; }
        var project = summary?.ProjectName ?? plots.Select(x => x.ProjectName).FirstOrDefault(x => x is not null) ?? "";
        var block = summary?.Block ?? plots.Select(x => x.Block).FirstOrDefault(x => x is not null);
        var plotNo = summary?.PlotNumber ?? string.Join(",", plots.Select(x => x.PlotNumber).Where(x => x is not null));

        var booking = new PlotBookingResponse
        {
            ErcId = summary?.FileNo ?? plots.Select(x => x.FileNo).FirstOrDefault(x => x is not null) ?? customerId.ToString(),
            CustomerName = summary?.CustomerName ?? plots.Select(x => x.PlotOwner).FirstOrDefault(x => x is not null) ?? "",
            Mobile = summary?.Phone,
            Address = lines.Select(x => x.Address).FirstOrDefault(x => x is not null),
            PlotName = PlotRules.PlotName(project, block, plotNo),
            SaleDate = saleDate.Value.Date,
            Katha = katha,
            RatePerKatha = Math.Round(total / katha, 2),
            BookingMoneyPerKatha = Math.Round(bookingMoney / katha, 2),
            DownPaymentPercent = Math.Round(downPayment * 100 / total, 2),
            InstallmentMonths = months,
            // Not kept in the ERP.
            SurchargePercent = 25,
            ExtraYears = 0,
            TotalValue = total,
            IsActive = true,
        };

        var credit = PlotCreditCalculator.Calculate(new PlotCreditInput(
            booking.Katha, booking.RatePerKatha, booking.BookingMoneyPerKatha, booking.DownPaymentPercent,
            booking.InstallmentMonths, booking.SurchargePercent, booking.ExtraYears, booking.SaleDate,
            payments.Select(x => new PlotReceipt(x.EntryDate!.Value, x.CreditAmount)).ToList()), DateTime.Today);

        var running = 0m;
        var ledger = payments.Select(x =>
        {
            running += x.CreditAmount;
            return new PlotLedgerLine
            {
                ReceiptNo = x.VoucherCode ?? x.MemoNo ?? "",
                ReceiptDate = x.EntryDate!.Value,
                PaymentMode = x.PaymentType ?? x.LedgerType,
                Remarks = x.MemoNo is null ? x.Remarks : $"{x.Remarks} | Memo {x.MemoNo}",
                Amount = x.CreditAmount,
                TotalReceived = running,
                Balance = credit.TotalValue - running,
            };
        }).ToList();

        return Result.Success(new PlotStatementResponse { Booking = booking, Credit = credit, Ledger = ledger });
    }
}
