namespace SchoolManagementSystem.Application.School.Plots;

internal static class PlotRules
{
    public static string? CheckTerms(decimal bookingPerKatha, decimal downPercent, int months, decimal surchargePercent, int extraYears)
    {
        if (bookingPerKatha < 0) return "Booking money cannot be negative.";
        if (downPercent < 0 || downPercent > 100) return "Down payment % must be between 0 and 100.";
        if (months < 1 || months > 600) return "Installments must be between 1 and 600 months.";
        if (surchargePercent < 0 || surchargePercent > 100) return "Surcharge % must be between 0 and 100.";
        if (extraYears < 0 || extraYears > 20) return "Extra years must be between 0 and 20.";
        return null;
    }

    public static string? Clean(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    public static string PlotName(string project, string? block, string plotNo)
        => string.IsNullOrEmpty(block) ? $"{project} / Plot {plotNo}" : $"{project} / Block {block} / Plot {plotNo}";
}
