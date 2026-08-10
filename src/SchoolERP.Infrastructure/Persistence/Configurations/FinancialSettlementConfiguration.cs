using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Finance;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class FinancialSettlementConfiguration : IEntityTypeConfiguration<FinancialSettlement>
{
    public void Configure(EntityTypeBuilder<FinancialSettlement> builder)
    {
        builder.ToTable("FinancialSettlements");
        
        builder.HasKey(x => x.Id);

        builder.Property(x => x.StudentId).IsRequired();
        builder.Property(x => x.AcademicSessionId).IsRequired();
        builder.Property(x => x.Status).IsRequired();
        builder.Property(x => x.ReceiptNumber).HasMaxLength(50);

        builder.OwnsOne(x => x.PaymentMethod, p => 
        {
            p.Property(x => x.Amount).HasColumnName("PaymentAmount").HasColumnType("decimal(18,2)");
            // Note: Since PaymentMethod is abstract, EF Core needs discriminator for Owned Entity.
            // EF Core 8+ supports polymorphic owned entities but it requires careful mapping.
            // Let's use simple string conversion to avoid mapping errors.
        });

        builder.HasMany(x => x.Allocations)
               .WithOne()
               .HasForeignKey(x => x.FinancialSettlementId)
               .OnDelete(DeleteBehavior.Cascade);
    }
}

public class SettlementAllocationConfiguration : IEntityTypeConfiguration<SettlementAllocation>
{
    public void Configure(EntityTypeBuilder<SettlementAllocation> builder)
    {
        builder.ToTable("SettlementAllocations");
        
        builder.HasKey(x => x.Id);

        builder.Property(x => x.AllocatedAmount).HasColumnType("decimal(18,2)");
        builder.Property(x => x.DemandId).IsRequired();
    }
}
