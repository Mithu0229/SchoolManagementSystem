using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SchoolManagementSystem.Infrastructure.Persistence.Configurations;

public class PlotPaymentSchemeConfiguration : AuditableEntityConfiguration<PlotPaymentScheme>
{
    public override void Configure(EntityTypeBuilder<PlotPaymentScheme> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.SchemeName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.BookingMoneyPerKatha).HasPrecision(18, 2);
        builder.Property(x => x.DownPaymentPercent).HasPrecision(5, 2);
        builder.Property(x => x.SurchargePercent).HasPrecision(5, 2);
        builder.ToTable("tb_plot_PaymentSchemes");
    }
}

public class PlotConfiguration : AuditableEntityConfiguration<Plot>
{
    public override void Configure(EntityTypeBuilder<Plot> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.ProjectName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.BlockName).HasMaxLength(50);
        builder.Property(x => x.PlotNo).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Katha).HasPrecision(10, 2);
        builder.Property(x => x.RatePerKatha).HasPrecision(18, 2);
        builder.HasIndex(x => new { x.TenantId, x.ProjectName, x.BlockName, x.PlotNo })
            .IsUnique().HasFilter("[IsDeleted] = 0");
        builder.ToTable("tb_plot_Plots");
    }
}

public class PlotBookingConfiguration : AuditableEntityConfiguration<PlotBooking>
{
    public override void Configure(EntityTypeBuilder<PlotBooking> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.ErcId).HasMaxLength(50).IsRequired();
        builder.Property(x => x.CustomerName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Mobile).HasMaxLength(30);
        builder.Property(x => x.Address).HasMaxLength(300);
        builder.Property(x => x.Katha).HasPrecision(10, 2);
        builder.Property(x => x.RatePerKatha).HasPrecision(18, 2);
        builder.Property(x => x.BookingMoneyPerKatha).HasPrecision(18, 2);
        builder.Property(x => x.DownPaymentPercent).HasPrecision(5, 2);
        builder.Property(x => x.SurchargePercent).HasPrecision(5, 2);
        builder.HasOne(x => x.Plot).WithMany().HasForeignKey(x => x.PlotId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TenantId, x.ErcId }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.HasIndex(x => x.PlotId).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.ToTable("tb_plot_Bookings");
    }
}

public class PlotCollectionConfiguration : AuditableEntityConfiguration<PlotCollection>
{
    public override void Configure(EntityTypeBuilder<PlotCollection> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.ReceiptNo).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Amount).HasPrecision(18, 2);
        builder.Property(x => x.PaymentMode).HasMaxLength(30);
        builder.Property(x => x.Remarks).HasMaxLength(300);
        builder.HasOne(x => x.PlotBooking).WithMany().HasForeignKey(x => x.PlotBookingId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(x => new { x.TenantId, x.ReceiptNo }).IsUnique().HasFilter("[IsDeleted] = 0");
        builder.ToTable("tb_plot_Collections");
    }
}
