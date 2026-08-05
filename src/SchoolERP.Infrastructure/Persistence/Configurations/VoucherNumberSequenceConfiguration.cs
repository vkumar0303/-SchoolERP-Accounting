using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class VoucherNumberSequenceConfiguration : IEntityTypeConfiguration<VoucherNumberSequence>
{
    public void Configure(EntityTypeBuilder<VoucherNumberSequence> builder)
    {
        builder.HasKey(x => x.Id);

        // Required uniquely by Organization, FinancialYear and VoucherType
        builder.HasIndex(x => new { x.OrganizationId, x.FinancialYearId, x.VoucherType })
            .IsUnique();

        builder.Property(x => x.VoucherType).HasConversion<string>().HasMaxLength(50);

        builder.HasOne<Organization>()
            .WithMany()
            .HasForeignKey(x => x.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<FinancialYear>()
            .WithMany()
            .HasForeignKey(x => x.FinancialYearId)
            .OnDelete(DeleteBehavior.Restrict);

        // Optimistic Concurrency token
        builder.Property<byte[]>("RowVersion").IsRowVersion();
    }
}
