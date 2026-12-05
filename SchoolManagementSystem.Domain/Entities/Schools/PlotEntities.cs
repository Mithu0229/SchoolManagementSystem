namespace SchoolManagementSystem.Domain.Entities;

/// <summary>Booking terms that apply to sales inside a date range.</summary>
public class PlotPaymentScheme : AuditableEntity
{
    public required string SchemeName { get; set; }
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public decimal BookingMoneyPerKatha { get; set; }
    public decimal DownPaymentPercent { get; set; }
    public int InstallmentMonths { get; set; }
    public decimal SurchargePercent { get; set; }
    public int ExtraYears { get; set; }
}

public class Plot : AuditableEntity
{
    public required string ProjectName { get; set; }
    public string? BlockName { get; set; }
    public required string PlotNo { get; set; }
    public decimal Katha { get; set; }
    public decimal RatePerKatha { get; set; }
}

/// <summary>A sale. Keeps its own copy of the terms so later scheme edits never change it.</summary>
public class PlotBooking : AuditableEntity
{
    public required string ErcId { get; set; }
    public required string CustomerName { get; set; }
    public string? Mobile { get; set; }
    public string? Address { get; set; }
    public Guid PlotId { get; set; }
    public DateTime SaleDate { get; set; }
    public decimal Katha { get; set; }
    public decimal RatePerKatha { get; set; }
    public decimal BookingMoneyPerKatha { get; set; }
    public decimal DownPaymentPercent { get; set; }
    public int InstallmentMonths { get; set; }
    public decimal SurchargePercent { get; set; }
    public int ExtraYears { get; set; }
    public virtual Plot? Plot { get; set; }
}

/// <summary>Money received against a booking.</summary>
public class PlotCollection : AuditableEntity
{
    public Guid PlotBookingId { get; set; }
    public required string ReceiptNo { get; set; }
    public DateTime ReceiptDate { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentMode { get; set; }
    public string? Remarks { get; set; }
    public virtual PlotBooking? PlotBooking { get; set; }
}
