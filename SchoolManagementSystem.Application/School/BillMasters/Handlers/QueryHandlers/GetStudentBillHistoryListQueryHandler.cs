using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.BillMasters.Models;
using SchoolManagementSystem.Application.School.BillMasters.Queries;
using SchoolManagementSystem.Domain.Enums;
using System.Globalization;

namespace SchoolManagementSystem.Application.School.BillMasters.Handlers.QueryHandlers;

public class GetStudentBillHistoryListQueryHandler : IHttpRequestHandler<GetStudentBillHistoryListQuery>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetStudentBillHistoryListQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IResult> Handle(GetStudentBillHistoryListQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var pagedRequest = request.PagedRequest ?? new PagedRequest();

            var cashQuery = _unitOfWork.CashBookRepository.GetAllNoneDeleted(false, true)
                .Where(c => c.Debit > 0);

            var bankQuery = _unitOfWork.BankBookRepository.GetAllNoneDeleted(false, true)
                .Where(b => b.Debit > 0);

            var billsQuery = _unitOfWork.BillMasterRepository.GetAllNoneDeleted(false, true);

            var query = billsQuery.Select(b => new
            {
                b.Id,
                b.AdmissionId,
                StudentId = b.Admission != null ? (Guid?)b.Admission.StudentId : null,
                StudentName = b.Admission != null && b.Admission.Student != null ? (b.Admission.Student.FullName ?? "") : "",
                StdCID = b.Admission != null && b.Admission.Student != null ? (b.Admission.Student.StdCID ?? "") : "",
                b.BillMonth,
                b.BillYear,
                VoucherNo = b.VoucherNo ?? "",
                b.TotalAmount,
                b.CollectionAmount,
                b.IsPaid,
                b.TransactionType,
                TotalPaidCashAmount = cashQuery.Where(c => c.BillMasterId == b.Id).Sum(c => (decimal?)c.Debit) ?? 0m,
                TotalPaidBkashAmount = bankQuery.Where(bk => bk.BillMasterId == b.Id && bk.TransactionType == TransactionType.Bkash).Sum(bk => (decimal?)bk.Debit) ?? 0m,
                TotalPaidBankAmount = bankQuery.Where(bk => bk.BillMasterId == b.Id && bk.TransactionType == TransactionType.Bank).Sum(bk => (decimal?)bk.Debit) ?? 0m,
                CashTrxDate = cashQuery.Where(c => c.BillMasterId == b.Id).Max(c => (DateTime?)c.TransactionDate),
                BankTrxDate = bankQuery.Where(bk => bk.BillMasterId == b.Id).Max(bk => (DateTime?)bk.TransactionDate),
                b.PaymentDate,
                b.CreatedDate
            });

            // Search filter
            if (!string.IsNullOrWhiteSpace(pagedRequest.Search))
            {
                var search = pagedRequest.Search.Trim().ToLower();
                query = query.Where(x =>
                    x.StudentName.ToLower().Contains(search) ||
                    x.StdCID.ToLower().Contains(search) ||
                    x.BillMonth.ToString().Contains(search) ||
                    x.BillYear.ToString().Contains(search) ||
                    x.VoucherNo.ToLower().Contains(search)
                );
            }

            // Custom Filters (e.g., from UI filters)
            if (pagedRequest.Filters != null && pagedRequest.Filters.Count > 0)
            {
                foreach (var filter in pagedRequest.Filters)
                {
                    if (filter.Value == null || string.IsNullOrWhiteSpace(filter.Value.ToString())) continue;
                    var valStr = filter.Value.ToString()!.Trim();

                    switch (filter.Field.ToLower())
                    {
                        case "stdcid":
                            query = query.Where(x => x.StdCID.ToLower() == valStr.ToLower());
                            break;
                        case "studentid":
                            if (Guid.TryParse(valStr, out var sGuid))
                                query = query.Where(x => x.StudentId == sGuid);
                            break;
                        case "billmonth":
                        case "month":
                            if (int.TryParse(valStr, out var mVal))
                                query = query.Where(x => x.BillMonth == mVal);
                            break;
                        case "billyear":
                        case "year":
                            if (int.TryParse(valStr, out var yVal))
                                query = query.Where(x => x.BillYear == yVal);
                            break;
                        case "fromdate":
                            if (DateTime.TryParse(valStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var fromDate))
                            {
                                var from = fromDate.Date;
                                query = query.Where(x => x.PaymentDate != null && x.PaymentDate >= from);
                            }
                            break;
                        case "todate":
                            if (DateTime.TryParse(valStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out var toDate))
                            {
                                var toExclusive = toDate.Date.AddDays(1);
                                query = query.Where(x => x.PaymentDate != null && x.PaymentDate < toExclusive);
                            }
                            break;
                    }
                }
            }

            var rawBills = await query.ToListAsync(cancellationToken);

            var monthNames = new[] { "", "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

            var groupedItems = rawBills
                .GroupBy(x =>
                {
                    bool hasPayment = (x.TotalPaidCashAmount + x.TotalPaidBkashAmount + x.TotalPaidBankAmount) > 0
                        || x.CollectionAmount > 0
                        || x.IsPaid;
                    string groupKey = hasPayment && !string.IsNullOrWhiteSpace(x.VoucherNo)
                        ? x.VoucherNo.Trim()
                        : x.Id.ToString();
                    return new
                    {
                        GroupKey = groupKey,
                        StdCID = x.StdCID.Trim(),
                        HasPayment = hasPayment
                    };
                })
                .Select(g =>
                {
                    var ordered = g.OrderBy(x => x.BillYear).ThenBy(x => x.BillMonth).ToList();
                    var first = ordered.First();

                    decimal ledgerCash = ordered.Sum(x => x.TotalPaidCashAmount);
                    decimal ledgerBkash = ordered.Sum(x => x.TotalPaidBkashAmount);
                    decimal ledgerBank = ordered.Sum(x => x.TotalPaidBankAmount);
                    decimal ledgerPaid = ledgerCash + ledgerBkash + ledgerBank;

                    // Fallback if CashBook/BankBook rows are absent
                    if (ledgerPaid == 0)
                    {
                        foreach (var b in ordered)
                        {
                            decimal paid = b.CollectionAmount > 0 ? b.CollectionAmount : (b.IsPaid ? b.TotalAmount : 0m);
                            if (b.TransactionType == TransactionType.Bkash) ledgerBkash += paid;
                            else if (b.TransactionType == TransactionType.Bank) ledgerBank += paid;
                            else ledgerCash += paid;
                        }
                        ledgerPaid = ledgerCash + ledgerBkash + ledgerBank;
                    }

                    decimal totalAmount = ordered.Sum(x => x.TotalAmount);
                    decimal totalDue = Math.Max(0m, totalAmount - ledgerPaid);

                    DateTime? maxCashTrx = ordered.Max(x => x.CashTrxDate);
                    DateTime? maxBankTrx = ordered.Max(x => x.BankTrxDate);
                    DateTime? maxPaymentDate = ordered.Max(x => x.PaymentDate);

                    DateTime? trxDate = null;
                    if (maxCashTrx.HasValue && maxBankTrx.HasValue)
                        trxDate = maxCashTrx > maxBankTrx ? maxCashTrx : maxBankTrx;
                    else
                        trxDate = maxCashTrx ?? maxBankTrx ?? maxPaymentDate;

                    string status = totalAmount == 0
                        ? "Paid"
                        : (ledgerPaid <= 0 ? "Unpaid" : (totalDue <= 0 ? "Paid" : "Partial"));

                    var periodLabels = ordered
                        .Select(x =>
                        {
                            var mLabel = x.BillMonth >= 1 && x.BillMonth <= 12 ? monthNames[x.BillMonth] : x.BillMonth.ToString();
                            return $"{mLabel} {x.BillYear}";
                        })
                        .Distinct()
                        .ToList();

                    return new StudentBillHistoryResponse
                    {
                        Id = first.Id,
                        AdmissionId = first.AdmissionId,
                        StudentId = first.StudentId,
                        StudentName = string.IsNullOrWhiteSpace(first.StudentName) ? "N/A" : first.StudentName,
                        StdCID = string.IsNullOrWhiteSpace(g.Key.StdCID) ? "N/A" : g.Key.StdCID,
                        BillMonth = first.BillMonth,
                        MonthName = string.Join(", ", periodLabels),
                        BillYear = first.BillYear,
                        VoucherNo = g.Key.HasPayment && !string.IsNullOrWhiteSpace(first.VoucherNo) ? first.VoucherNo.Trim() : null,
                        BillCount = ordered.Count,
                        TotalAmount = totalAmount,
                        TotalPaidAmount = ledgerPaid,
                        TotalDueAmount = totalDue,
                        TotalPaidBkashAmount = ledgerBkash,
                        TotalPaidCashAmount = ledgerCash,
                        TotalPaidBankAmount = ledgerBank,
                        TransactionDate = trxDate,
                        FormattedTransactionDate = trxDate?.ToString("dd MMM yyyy hh:mm tt"),
                        PaymentStatus = status,
                        CreatedDate = ordered.Max(x => x.CreatedDate)
                    };
                })
                .ToList();

            // Apply paymentStatus filter at voucher level if provided
            if (pagedRequest.Filters != null && pagedRequest.Filters.Count > 0)
            {
                var statusFilter = pagedRequest.Filters.FirstOrDefault(f => f.Field.Equals("paymentstatus", StringComparison.OrdinalIgnoreCase));
                var valStr = statusFilter?.Value?.ToString()?.Trim();
                if (!string.IsNullOrWhiteSpace(valStr))
                {
                    if (valStr.Equals("paid", StringComparison.OrdinalIgnoreCase))
                        groupedItems = groupedItems.Where(x => x.PaymentStatus == "Paid").ToList();
                    else if (valStr.Equals("partial", StringComparison.OrdinalIgnoreCase))
                        groupedItems = groupedItems.Where(x => x.PaymentStatus == "Partial").ToList();
                    else if (valStr.Equals("unpaid", StringComparison.OrdinalIgnoreCase) || valStr.Equals("due", StringComparison.OrdinalIgnoreCase))
                        groupedItems = groupedItems.Where(x => x.TotalPaidAmount <= 0).ToList();
                }
            }

            var totalRecord = groupedItems.Count;

            // Sorting
            var sortCol = pagedRequest.SortColumn?.Trim().ToLower() ?? "transactiondate";
            bool isDesc = string.Equals(pagedRequest.SortDirection, "desc", StringComparison.OrdinalIgnoreCase)
                || string.IsNullOrWhiteSpace(pagedRequest.SortDirection);

            groupedItems = sortCol switch
            {
                "studentname" => (isDesc ? groupedItems.OrderByDescending(x => x.StudentName) : groupedItems.OrderBy(x => x.StudentName)).ToList(),
                "stdcid" => (isDesc ? groupedItems.OrderByDescending(x => x.StdCID) : groupedItems.OrderBy(x => x.StdCID)).ToList(),
                "voucherno" => (isDesc ? groupedItems.OrderByDescending(x => x.VoucherNo) : groupedItems.OrderBy(x => x.VoucherNo)).ToList(),
                "billcount" => (isDesc ? groupedItems.OrderByDescending(x => x.BillCount) : groupedItems.OrderBy(x => x.BillCount)).ToList(),
                "totalamount" => (isDesc ? groupedItems.OrderByDescending(x => x.TotalAmount) : groupedItems.OrderBy(x => x.TotalAmount)).ToList(),
                "totalpaidamount" => (isDesc ? groupedItems.OrderByDescending(x => x.TotalPaidAmount) : groupedItems.OrderBy(x => x.TotalPaidAmount)).ToList(),
                "totaldueamount" => (isDesc ? groupedItems.OrderByDescending(x => x.TotalDueAmount) : groupedItems.OrderBy(x => x.TotalDueAmount)).ToList(),
                "totalpaidcashamount" => (isDesc ? groupedItems.OrderByDescending(x => x.TotalPaidCashAmount) : groupedItems.OrderBy(x => x.TotalPaidCashAmount)).ToList(),
                "totalpaidbkashamount" => (isDesc ? groupedItems.OrderByDescending(x => x.TotalPaidBkashAmount) : groupedItems.OrderBy(x => x.TotalPaidBkashAmount)).ToList(),
                "billyear" => (isDesc ? groupedItems.OrderByDescending(x => x.BillYear).ThenByDescending(x => x.BillMonth) : groupedItems.OrderBy(x => x.BillYear).ThenBy(x => x.BillMonth)).ToList(),
                "billmonth" => (isDesc ? groupedItems.OrderByDescending(x => x.BillMonth) : groupedItems.OrderBy(x => x.BillMonth)).ToList(),
                "transactiondate" => (isDesc ? groupedItems.OrderByDescending(x => x.TransactionDate ?? x.CreatedDate) : groupedItems.OrderBy(x => x.TransactionDate ?? x.CreatedDate)).ToList(),
                _ => groupedItems.OrderByDescending(x => x.TransactionDate ?? x.CreatedDate).ToList()
            };

            // Paging - Page is 0-based (sent by the shared app-table: first page = 0)
            if (pagedRequest.PageSize > 0)
            {
                groupedItems = groupedItems.Skip(Math.Max(0, pagedRequest.Page) * pagedRequest.PageSize).Take(pagedRequest.PageSize).ToList();
            }

            return Result.Success(new PagedResult<StudentBillHistoryResponse>
            {
                Items = groupedItems,
                TotalRecord = totalRecord,
                Page = pagedRequest.Page,
                PageSize = pagedRequest.PageSize
            });
        }
        catch (Exception ex)
        {
            return Result.Fail<PagedResult<StudentBillHistoryResponse>>(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}
