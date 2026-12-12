using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SchoolManagementSystem.Infrastructure.Persistence.Configurations;

// The unique indexes are what stop a sync from storing the same ERP row twice.

public class ErpCustomerPlotConfiguration : AuditableEntityConfiguration<ErpCustomerPlot>
{
    public override void Configure(EntityTypeBuilder<ErpCustomerPlot> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.ErpKey).HasMaxLength(200).IsRequired();
        builder.Property(x => x.PlotOwner).HasMaxLength(200);
        builder.Property(x => x.ProjectName).HasMaxLength(200);
        builder.Property(x => x.PlotName).HasMaxLength(200);
        builder.Property(x => x.PlotNumber).HasMaxLength(100);
        builder.Property(x => x.FileNo).HasMaxLength(50);
        builder.Property(x => x.Road).HasMaxLength(100);
        builder.Property(x => x.Block).HasMaxLength(50);
        builder.Property(x => x.Facing).HasMaxLength(50);
        builder.Property(x => x.SaleStatus).HasMaxLength(50);
        builder.Property(x => x.PlotSize).HasPrecision(10, 2);
        builder.Property(x => x.PerKathaPrice).HasPrecision(18, 2);
        builder.Property(x => x.TotalPrice).HasPrecision(18, 2);
        builder.Property(x => x.BookingMoney).HasPrecision(18, 2);
        builder.Property(x => x.DownPayment).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.TenantId, x.ErpKey }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(x => new { x.TenantId, x.CustomerId });
        builder.ToTable("ERP_CustomerPlots");
    }
}

public class ErpLedgerSummaryConfiguration : AuditableEntityConfiguration<ErpLedgerSummary>
{
    public override void Configure(EntityTypeBuilder<ErpLedgerSummary> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.CustomerName).HasMaxLength(200);
        builder.Property(x => x.ProjectName).HasMaxLength(200);
        builder.Property(x => x.FileNo).HasMaxLength(50);
        builder.Property(x => x.PlotNumber).HasMaxLength(100);
        builder.Property(x => x.Block).HasMaxLength(50);
        builder.Property(x => x.Phone).HasMaxLength(50);
        builder.Property(x => x.RefName).HasMaxLength(200);
        builder.Property(x => x.PlotSize).HasPrecision(10, 2);
        builder.Property(x => x.TotalBill).HasPrecision(18, 2);
        builder.Property(x => x.TotalReceive).HasPrecision(18, 2);
        builder.Property(x => x.TotalDue).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.TenantId, x.CustomerId }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.ToTable("ERP_LedgerSummaries");
    }
}

public class ErpLedgerLineConfiguration : AuditableEntityConfiguration<ErpLedgerLine>
{
    public override void Configure(EntityTypeBuilder<ErpLedgerLine> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.ErpKey).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Remarks).HasMaxLength(500);
        builder.Property(x => x.PaymentType).HasMaxLength(50);
        builder.Property(x => x.LedgerType).HasMaxLength(50);
        builder.Property(x => x.MemoNo).HasMaxLength(50);
        builder.Property(x => x.VoucherCode).HasMaxLength(100);
        builder.Property(x => x.Address).HasMaxLength(300);
        builder.Property(x => x.DebitAmount).HasPrecision(18, 2);
        builder.Property(x => x.CreditAmount).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.TenantId, x.CustomerId, x.ErpKey }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.ToTable("ERP_LedgerLines");
    }
}
