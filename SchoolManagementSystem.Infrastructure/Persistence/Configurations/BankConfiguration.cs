using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace SchoolManagementSystem.Infrastructure.Persistence.Configurations;

public class BankConfiguration : AuditableEntityConfiguration<Bank>
{
    public override void Configure(EntityTypeBuilder<Bank> entityTypeBuilder)
    {
        base.Configure(entityTypeBuilder);

        entityTypeBuilder.Property(x => x.BankName).HasMaxLength(150).IsRequired();
        entityTypeBuilder.Property(x => x.BranchName).HasMaxLength(150);
        entityTypeBuilder.Property(x => x.AccountNo).HasMaxLength(100);
        entityTypeBuilder.Property(x => x.AccountName).HasMaxLength(150);
        entityTypeBuilder.Property(x => x.RoutingNo).HasMaxLength(50);
        entityTypeBuilder.ToTable("tb_sch_Banks");
    }
}
