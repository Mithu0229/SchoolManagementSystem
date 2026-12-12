namespace SchoolManagementSystem.Domain.Entities;

// Copies of Principal Group ERP API data (erpapi.principalgrouperp.com), refreshed by "Sync from ERP".
// Each row keeps the ERP's own key, so a sync updates it in place instead of adding it again,
// and RawJson keeps the full ERP row as it was received.

/// <summary>One row of ERP Plots/GetCustomerPlots. Unique per tenant on ErpKey (the ERP plot id).</summary>
public class ErpCustomerPlot : AuditableEntity
{
    public required string ErpKey { get; set; }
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
    public string? RawJson { get; set; }
    public DateTime LastSyncedAt { get; set; }
}

/// <summary>One row of ERP CustomerLedger/GetCustomerLedgerSummaryReport. Unique per tenant on CustomerId.</summary>
public class ErpLedgerSummary : AuditableEntity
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
    public string? RawJson { get; set; }
    public DateTime LastSyncedAt { get; set; }
}

/// <summary>One row of ERP CustomerLedger/GetCustomerLedgerMapInfo. Unique per tenant on CustomerId + ErpKey.</summary>
public class ErpLedgerLine : AuditableEntity
{
    public long CustomerId { get; set; }
    /// <summary>The ERP row id when the ERP sends one, otherwise built from date, voucher, memo and amounts.</summary>
    public required string ErpKey { get; set; }
    public DateTime? EntryDate { get; set; }
    public string? Remarks { get; set; }
    public string? PaymentType { get; set; }
    public string? LedgerType { get; set; }
    public string? MemoNo { get; set; }
    public string? VoucherCode { get; set; }
    public decimal DebitAmount { get; set; }
    public decimal CreditAmount { get; set; }
    public string? Address { get; set; }
    public string? RawJson { get; set; }
    public DateTime LastSyncedAt { get; set; }
}
