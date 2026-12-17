using Microsoft.EntityFrameworkCore;
using SchoolManagementSystem.Application.Common;
using SchoolManagementSystem.Application.School.BillMasters.Models;
using SchoolManagementSystem.Application.School.BillMasters.Queries;
using SchoolManagementSystem.Domain.Enums;

namespace SchoolManagementSystem.Application.School.BillMasters.Handlers.QueryHandlers;

public class GetVoucherMoneyReceiptQueryHandler : IHttpRequestHandler<GetVoucherMoneyReceiptQuery>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetVoucherMoneyReceiptQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IResult> Handle(GetVoucherMoneyReceiptQuery request, CancellationToken cancellationToken)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.VoucherNo))
                return Result.Fail<MoneyReceiptResponse>(StatusCodes.Status406NotAcceptable, "VoucherNo is required.");

            var voucherNo = request.VoucherNo.Trim();
            var stdCidFilter = request.StdCID?.Trim();

            var billsQuery = _unitOfWork.BillMasterRepository.GetAllNoneDeleted(true)
                .Include(x => x.Admission).ThenInclude(a => a.Student).ThenInclude(s => s.GuardianInfo)
                .Include(x => x.Admission).ThenInclude(a => a.Class)
                .Include(x => x.Details).ThenInclude(d => d.FeeHead)
                .Where(x => x.VoucherNo != null && x.VoucherNo.Trim() == voucherNo);

            if (!string.IsNullOrWhiteSpace(stdCidFilter) && !stdCidFilter.Equals("N/A", StringComparison.OrdinalIgnoreCase))
            {
                billsQuery = billsQuery.Where(x => x.Admission != null && x.Admission.Student != null && x.Admission.Student.StdCID == stdCidFilter);
            }

            var bills = await billsQuery
                .OrderBy(x => x.BillYear)
                .ThenBy(x => x.BillMonth)
                .Select(x => new
                {
                    BillMasterId = x.Id,
                    FullName = x.Admission.Student.FullName,
                    StdCID = x.Admission.Student.StdCID,
                    StudentPhone = x.Admission.Student.StudentPhone,
                    FatherMobile = x.Admission.Student.GuardianInfo != null ? x.Admission.Student.GuardianInfo.FatherMobile : null,
                    ClassName = x.Admission.Class.ClassName,
                    TotalAmount = x.TotalAmount,
                    BillMonth = x.BillMonth,
                    BillYear = x.BillYear,
                    VoucherNo = x.VoucherNo,
                    PaymentDate = x.PaymentDate,
                    IsPaid = x.IsPaid,
                    CollectionAmount = x.CollectionAmount,
                    TransactionType = x.TransactionType,
                    Details = x.Details.Where(d => !d.IsDeleted).Select(d => new
                    {
                        AccountHead = d.FeeHead.FeeHeadName,
                        Amount = d.Amount
                    }).ToList()
                })
                .ToListAsync(cancellationToken);

            if (!bills.Any())
                return Result.Fail<MoneyReceiptResponse>(StatusCodes.Status404NotFound, "Voucher receipt not found.");

            var billIds = bills.Select(b => b.BillMasterId).ToList();

            var cashEntries = await _unitOfWork.CashBookRepository.GetAllNoneDeleted(false, true)
                .Where(c => billIds.Contains(c.BillMasterId) && c.Debit > 0)
                .OrderBy(c => c.TransactionDate)
                .ToListAsync(cancellationToken);

            var bankEntries = await _unitOfWork.BankBookRepository.GetAllNoneDeleted(false, true)
                .Where(b => billIds.Contains(b.BillMasterId) && b.Debit > 0)
                .OrderBy(b => b.TransactionDate)
                .ToListAsync(cancellationToken);

            decimal cashAmount = cashEntries.Sum(c => c.Debit);
            decimal bkashAmount = bankEntries.Where(b => b.TransactionType == TransactionType.Bkash).Sum(b => b.Debit);
            decimal bankAmount = bankEntries.Where(b => b.TransactionType == TransactionType.Bank).Sum(b => b.Debit);
            decimal totalPaidAmount = cashAmount + bkashAmount + bankAmount;

            if (totalPaidAmount == 0)
            {
                foreach (var b in bills)
                {
                    decimal paid = b.CollectionAmount > 0 ? b.CollectionAmount : (b.IsPaid ? b.TotalAmount : 0m);
                    if (b.TransactionType == TransactionType.Bkash) bkashAmount += paid;
                    else if (b.TransactionType == TransactionType.Bank) bankAmount += paid;
                    else cashAmount += paid;
                }
                totalPaidAmount = cashAmount + bkashAmount + bankAmount;
            }

            decimal totalBilledAmount = bills.Sum(b => b.TotalAmount);
            decimal totalDueAmount = Math.Max(0m, totalBilledAmount - totalPaidAmount);
            string paymentStatus = totalBilledAmount == 0
                ? "Paid"
                : (totalPaidAmount <= 0 ? "Unpaid" : (totalDueAmount <= 0 ? "Paid" : "Partial"));

            var monthNames = new[] { "", "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };

            var periodLabels = bills
                .Select(b => b.BillMonth >= 1 && b.BillMonth <= 12
                    ? $"{monthNames[b.BillMonth]} {b.BillYear}"
                    : $"{b.BillMonth}/{b.BillYear}")
                .Distinct()
                .ToList();

            DateTime? latestTrxDate = null;
            if (cashEntries.Any() || bankEntries.Any())
            {
                var latestCash = cashEntries.Any() ? cashEntries.Max(c => c.TransactionDate) : (DateTime?)null;
                var latestBank = bankEntries.Any() ? bankEntries.Max(b => b.TransactionDate) : (DateTime?)null;
                latestTrxDate = latestCash.HasValue && latestBank.HasValue
                    ? (latestCash > latestBank ? latestCash : latestBank)
                    : (latestCash ?? latestBank);
            }

            var fallbackPaymentDate = bills.Max(b => b.PaymentDate);
            var receiptDate = (latestTrxDate ?? fallbackPaymentDate ?? DateTime.Now).ToString("dd MMM yyyy, hh:mm tt");

            var paymentRows = new List<MoneyReceiptPaymentRowResponse>();
            int pSn = 1;
            foreach (var c in cashEntries)
            {
                paymentRows.Add(new MoneyReceiptPaymentRowResponse
                {
                    SN = pSn++,
                    Source = "CashBook",
                    PaymentMethod = "Cash",
                    AccountOrBank = string.IsNullOrWhiteSpace(c.AccountNo) ? "Cash Counter" : c.AccountNo,
                    TrxNoOrVoucher = !string.IsNullOrWhiteSpace(c.VoucherNo) ? c.VoucherNo : voucherNo,
                    TransactionDate = c.TransactionDate.ToString("dd MMM yyyy hh:mm tt"),
                    Particulars = !string.IsNullOrWhiteSpace(c.Particulars) ? c.Particulars : "Cash Payment",
                    Amount = c.Debit
                });
            }

            foreach (var b in bankEntries)
            {
                paymentRows.Add(new MoneyReceiptPaymentRowResponse
                {
                    SN = pSn++,
                    Source = "BankBook",
                    PaymentMethod = b.TransactionType == TransactionType.Bkash ? "bKash" : "Bank",
                    AccountOrBank = !string.IsNullOrWhiteSpace(b.BankName) ? b.BankName : (b.TransactionType == TransactionType.Bkash ? "bKash" : "Bank"),
                    TrxNoOrVoucher = !string.IsNullOrWhiteSpace(b.TransactionNo) ? b.TransactionNo : (!string.IsNullOrWhiteSpace(b.VoucherNo) ? b.VoucherNo : voucherNo),
                    TransactionDate = b.TransactionDate.ToString("dd MMM yyyy hh:mm tt"),
                    Particulars = !string.IsNullOrWhiteSpace(b.Particulars) ? b.Particulars : $"{b.TransactionType} Payment",
                    Amount = b.Debit
                });
            }

            if (!paymentRows.Any() && totalPaidAmount > 0)
            {
                var firstTxType = bills.First().TransactionType;
                string method = firstTxType == TransactionType.Bkash ? "bKash" : (firstTxType == TransactionType.Bank ? "Bank" : "Cash");
                paymentRows.Add(new MoneyReceiptPaymentRowResponse
                {
                    SN = 1,
                    Source = method == "Cash" ? "CashBook" : "BankBook",
                    PaymentMethod = method,
                    AccountOrBank = method == "Cash" ? "Cash Counter" : method,
                    TrxNoOrVoucher = voucherNo,
                    TransactionDate = receiptDate,
                    Particulars = "Bill Collection",
                    Amount = totalPaidAmount
                });
            }

            var detailRows = new List<MoneyReceiptDetailResponse>();
            int dSn = 1;
            foreach (var b in bills)
            {
                string billMonthLabel = b.BillMonth >= 1 && b.BillMonth <= 12
                    ? $"{monthNames[b.BillMonth]} {b.BillYear}"
                    : $"{b.BillMonth}/{b.BillYear}";

                foreach (var d in b.Details)
                {
                    detailRows.Add(new MoneyReceiptDetailResponse
                    {
                        SN = dSn++,
                        AccountHead = d.AccountHead ?? "N/A",
                        Month = billMonthLabel,
                        TransID = voucherNo,
                        Amount = d.Amount
                    });
                }
            }

            var firstBill = bills.First();
            var response = new MoneyReceiptResponse
            {
                BillMasterId = firstBill.BillMasterId,
                StudentName = firstBill.FullName ?? "N/A",
                StudentID = firstBill.StdCID ?? "N/A",
                Phone = firstBill.StudentPhone ?? (firstBill.FatherMobile ?? "N/A"),
                ClassName = firstBill.ClassName ?? "N/A",
                Date = receiptDate,
                ManualMR = 0,
                InvID = voucherNo,
                TotalAmount = totalBilledAmount,
                TotalBilledAmount = totalBilledAmount,
                CashAmount = cashAmount,
                BankAmount = bankAmount,
                BkashAmount = bkashAmount,
                TotalPaidAmount = totalPaidAmount,
                TotalDueAmount = totalDueAmount,
                BillMonth = firstBill.BillMonth,
                BillYear = firstBill.BillYear,
                MonthName = string.Join(", ", periodLabels),
                VoucherNo = voucherNo,
                PaymentStatus = paymentStatus,
                Inword = NumberToWords(totalPaidAmount > 0 ? totalPaidAmount : totalBilledAmount),
                Details = detailRows,
                PaymentRows = paymentRows
            };

            return Result.Success(response);
        }
        catch (Exception ex)
        {
            return Result.Fail<MoneyReceiptResponse>(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    private static string NumberToWords(decimal doubleNumber)
    {
        var beforeFloatingPoint = (int)Math.Floor(doubleNumber);
        return $"{NumberToWords(beforeFloatingPoint)} Taka";
    }

    private static string NumberToWords(int number)
    {
        if (number == 0) return "zero";
        if (number < 0) return "minus " + NumberToWords(Math.Abs(number));

        string words = "";

        if ((number / 1000000) > 0)
        {
            words += NumberToWords(number / 1000000) + " million ";
            number %= 1000000;
        }
        if ((number / 1000) > 0)
        {
            words += NumberToWords(number / 1000) + " thousand ";
            number %= 1000;
        }
        if ((number / 100) > 0)
        {
            words += NumberToWords(number / 100) + " hundred ";
            number %= 100;
        }
        if (number > 0)
        {
            if (words != "") words += "and ";
            var unitsMap = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
            var tensMap = new[] { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

            if (number < 20)
                words += unitsMap[number];
            else
            {
                words += tensMap[number / 10];
                if ((number % 10) > 0)
                    words += "-" + unitsMap[number % 10];
            }
        }

        return words;
    }
}
