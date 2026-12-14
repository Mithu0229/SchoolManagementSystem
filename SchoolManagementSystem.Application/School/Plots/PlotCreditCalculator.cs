namespace SchoolManagementSystem.Application.School.Plots;

public record PlotReceipt(DateTime Date, decimal Amount);

/// <param name="DownPaymentPercent">Percent of total value, e.g. 20 for 20%.</param>
/// <param name="SurchargePercent">Added to each year's unpaid balance, e.g. 25 for 25%.</param>
/// <param name="ExtraYears">Schedule years shown after the installment term ends.</param>
public record PlotCreditInput(
    decimal Katha,
    decimal RatePerKatha,
    decimal BookingMoneyPerKatha,
    decimal DownPaymentPercent,
    int InstallmentMonths,
    decimal SurchargePercent,
    int ExtraYears,
    DateTime SaleDate,
    IReadOnlyList<PlotReceipt> Receipts);

public class PlotCreditRow
{
    public int YearNo { get; set; }
    public DateTime DueDate { get; set; }
    public decimal YearlyReceivable { get; set; }
    public decimal TotalReceivable { get; set; }
    public decimal YearReceived { get; set; }
    public decimal CumDue { get; set; }
    /// <summary>Cum.Due with the surcharge added ("25% + Cum.Credit").</summary>
    public decimal CumCredit { get; set; }
    /// <summary>
    /// Year 1: the year's Cum.Credit. Later years: the previous year's Cum.Credit plus this
    /// year's receivable, i.e. what was owed for the year before its receipts came in.
    /// </summary>
    public decimal TotalCumCredit { get; set; }
    /// <summary>True when the due date has not arrived yet.</summary>
    public bool IsProjected { get; set; }
}

public class PlotCreditResult
{
    public decimal BookingMoneyValue { get; set; }
    public decimal DownPaymentValue { get; set; }
    public decimal TotalValue { get; set; }
    public decimal PerInstallment { get; set; }
    public decimal YearlyInstallment { get; set; }
    public DateTime CloseDate { get; set; }
    public decimal TotalReceived { get; set; }
    public List<PlotCreditRow> Rows { get; set; } = new();
}

/// <summary>
/// The "Plot Credit Realization" workbook (Analysis sheet). Amounts are carried unrounded
/// between years, as Excel does, and rounded to 2 decimals only in the result.
/// </summary>
public static class PlotCreditCalculator
{
    public static PlotCreditResult Calculate(PlotCreditInput input, DateTime asOf)
    {
        if (input.InstallmentMonths <= 0)
            throw new ArgumentException("Installment months must be greater than zero.", nameof(input));

        var saleDate = input.SaleDate.Date;
        var totalValue = input.RatePerKatha * input.Katha;
        var bookingValue = input.Katha * input.BookingMoneyPerKatha;
        var downPayment = totalValue * input.DownPaymentPercent / 100m;
        var financed = totalValue - bookingValue - downPayment;

        var result = new PlotCreditResult
        {
            BookingMoneyValue = Round(bookingValue),
            DownPaymentValue = Round(downPayment),
            TotalValue = Round(totalValue),
            PerInstallment = Round(financed / input.InstallmentMonths),
            YearlyInstallment = Round(financed * 12 / input.InstallmentMonths),
            CloseDate = saleDate.AddMonths(input.InstallmentMonths),
            TotalReceived = Round(input.Receipts.Sum(x => x.Amount))
        };

        var years = (input.InstallmentMonths + 11) / 12 + Math.Max(input.ExtraYears, 0);
        // A receipt dated after the last row would otherwise vanish from the schedule.
        if (input.Receipts.Count > 0)
        {
            var latest = input.Receipts.Max(x => x.Date.Date);
            while (saleDate.AddMonths(12 * years) < latest) years++;
        }

        var carried = 0m;
        var previousDue = DateTime.MinValue;
        for (var year = 1; year <= years; year++)
        {
            var dueDate = saleDate.AddMonths(12 * year);
            var months = Math.Clamp(input.InstallmentMonths - 12 * (year - 1), 0, 12);
            var receivable = financed * months / input.InstallmentMonths;
            if (year == 1) receivable += bookingValue + downPayment;

            var totalReceivable = receivable + carried;
            var received = input.Receipts
                .Where(x => (year == 1 || x.Date.Date > previousDue) && x.Date.Date <= dueDate)
                .Sum(x => x.Amount);
            // Excel (Analysis sheet): Cum.Due = G20 = D20-F20, later G = I-F.
            var cumDue = totalReceivable - received;
            var previousCredit = carried;
            // Excel: Cum.Credit = G + G*25%, applied to every year as the sheet does.
            carried = cumDue * (1 + input.SurchargePercent / 100m);

            result.Rows.Add(new PlotCreditRow
            {
                YearNo = year,
                DueDate = dueDate,
                YearlyReceivable = Round(receivable),
                //TotalReceivable = Round(totalReceivable),
                YearReceived = Round(received),
                CumDue = Round(cumDue),
                CumCredit = Round(carried),
                // Excel: Total Cum.Credit = I20 = H20, later I = D + H(previous year).
                TotalCumCredit = Round(year == 1 ? carried : previousCredit + receivable),
                IsProjected = dueDate > asOf.Date
            });
            previousDue = dueDate;
        }

        return result;
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);
}
