namespace SchoolManagementSystem.Application.School.Plots;

public class PlotPaymentSchemeRequest
{
    public Guid Id { get; set; }
    public string SchemeName { get; set; } = "";
    public DateTime EffectiveFrom { get; set; }
    public DateTime? EffectiveTo { get; set; }
    public decimal BookingMoneyPerKatha { get; set; }
    public decimal DownPaymentPercent { get; set; }
    public int InstallmentMonths { get; set; }
    public decimal SurchargePercent { get; set; }
    public int ExtraYears { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PlotPaymentSchemeResponse : PlotPaymentSchemeRequest { }

public class PlotRequest
{
    public Guid Id { get; set; }
    public string ProjectName { get; set; } = "";
    public string? BlockName { get; set; }
    public string PlotNo { get; set; } = "";
    public decimal Katha { get; set; }
    public decimal RatePerKatha { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PlotResponse : PlotRequest
{
    public bool IsBooked { get; set; }
    public string Status => IsBooked ? "Booked" : "Available";
}

public class PlotDropdownResponse : DropdownModel
{
    public decimal Katha { get; set; }
    public decimal RatePerKatha { get; set; }
}

public class PlotBookingRequest
{
    public Guid Id { get; set; }
    public string ErcId { get; set; } = "";
    public string CustomerName { get; set; } = "";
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
    public bool IsActive { get; set; } = true;
}

public class PlotBookingResponse : PlotBookingRequest
{
    public string PlotName { get; set; } = "";
    public decimal TotalValue { get; set; }
}

public class PlotCollectionRequest
{
    public Guid Id { get; set; }
    public Guid PlotBookingId { get; set; }
    public string ReceiptNo { get; set; } = "";
    public DateTime ReceiptDate { get; set; }
    public decimal Amount { get; set; }
    public string? PaymentMode { get; set; }
    public string? Remarks { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PlotCollectionResponse : PlotCollectionRequest
{
    public string ErcId { get; set; } = "";
    public string CustomerName { get; set; } = "";
}

public class PlotLedgerLine
{
    public string ReceiptNo { get; set; } = "";
    public DateTime ReceiptDate { get; set; }
    public string? PaymentMode { get; set; }
    public string? Remarks { get; set; }
    public decimal Amount { get; set; }
    public decimal TotalReceived { get; set; }
    public decimal Balance { get; set; }
}

/// <summary>Everything the Credit Realization and Plot Ledger screens show.</summary>
public class PlotStatementResponse
{
    public PlotBookingResponse Booking { get; set; } = new();
    public PlotCreditResult Credit { get; set; } = new();
    public List<PlotLedgerLine> Ledger { get; set; } = new();
}
