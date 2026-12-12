namespace SchoolManagementSystem.Application.School.Plots.Erp;

/// <summary>
/// Read-only access to the Principal Group ERP API (erpapi.principalgrouperp.com).
/// Settings come from the "Erp" configuration section.
/// </summary>
public interface IErpClient
{
    /// <summary>ERP menu Sales &gt; Sales &amp; Collection Report &gt; "Customers : Plots" (Plots/GetCustomerPlots).</summary>
    Task<List<ErpPlotRow>> GetCustomerPlotsAsync(CancellationToken cancellationToken);

    /// <summary>ERP menu Sales &gt; Cust Ledger Summary (CustomerLedger/GetCustomerLedgerSummaryReport).</summary>
    Task<List<ErpSummaryRow>> GetLedgerSummaryAsync(CancellationToken cancellationToken);

    /// <summary>ERP menu Sales &gt; Cust Ledger Report (CustomerLedger/GetCustomerLedgerMapInfo).</summary>
    Task<List<ErpLedgerRow>> GetCustomerLedgerAsync(long customerId, DateTime from, DateTime to, CancellationToken cancellationToken);
}

/// <summary>The ERP could not be reached, refused the login, or answered with an error.</summary>
public class ErpException(string message) : Exception(message);

public class ErpPlotRow
{
    /// <summary>The ERP plot id.</summary>
    public string? Id { get; set; }
    public long CustomerId { get; set; }
    public string? PlotOwner { get; set; }
    public string? ProjectName { get; set; }
    public string? PlotName { get; set; }
    public string? PlotNumber { get; set; }
    public string? FileNo { get; set; }
    public string? Road { get; set; }
    public string? Block { get; set; }
    public decimal PlotSize { get; set; }
    public string? Facing { get; set; }
    public decimal PerKathaPrice { get; set; }
    public decimal TotalPrice { get; set; }
    public decimal BookingMoney { get; set; }
    public decimal DownPayment { get; set; }
    public string? SaleStatus { get; set; }
    public string RawJson { get; set; } = "";
}

public class ErpSummaryRow
{
    public long CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public string? ProjectName { get; set; }
    public string? FileNo { get; set; }
    public string? PlotNumber { get; set; }
    public string? Block { get; set; }
    public string? Phone { get; set; }
    public string? RefName { get; set; }
    public DateTime? FirstPayDate { get; set; }
    public DateTime? LastPayDate { get; set; }
    public int Installment { get; set; }
    public decimal PlotSize { get; set; }
    public decimal TotalBill { get; set; }
    public decimal TotalReceive { get; set; }
    public decimal TotalDue { get; set; }
    public string RawJson { get; set; } = "";
}

public class ErpLedgerRow
{
    /// <summary>The ERP ledger row id, when the ERP sends one.</summary>
    public string? Id { get; set; }
    public DateTime? EntryDate { get; set; }
    public string? Remarks { get; set; }
    public string? PaymentType { get; set; }
    public string? LedgerType { get; set; }
    public string? MemoNo { get; set; }
    public string? VoucherCode { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? Address { get; set; }
    public string RawJson { get; set; } = "";
}
