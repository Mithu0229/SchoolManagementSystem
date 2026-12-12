using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SchoolManagementSystem.Infrastructure.Persistence.Configurations;

public class AcademicSessionConfiguration : AuditableEntityConfiguration<AcademicSession>
{
    public override void Configure(EntityTypeBuilder<AcademicSession> entityTypeBuilder)
    {
        base.Configure(entityTypeBuilder);

        entityTypeBuilder.Property(x => x.SessionName).HasMaxLength(50).IsRequired();
        // These are calendar days. The browser sends local midnight as UTC (1 Jan in UTC+6 arrives as
        // 31 Dec 18:00), so round to the nearest day, both on save and for rows already stored that way.
        entityTypeBuilder.Property(x => x.FromDate).IsRequired()
            .HasConversion(v => v.AddHours(12).Date, v => v.AddHours(12).Date);
        entityTypeBuilder.Property(x => x.ToDate).IsRequired()
            .HasConversion(v => v.AddHours(12).Date, v => v.AddHours(12).Date);
        entityTypeBuilder.Property(x => x.IsCurrent).IsRequired();
        entityTypeBuilder.HasIndex(x => new { x.SessionName, x.IsDeleted }).IsUnique().HasFilter("\"IsDeleted\" = 0");
        entityTypeBuilder.ToTable("tb_sch_AcademicSessions");
    }
}
