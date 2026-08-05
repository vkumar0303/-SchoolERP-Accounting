using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class FinancialYearConfiguration : IEntityTypeConfiguration<FinancialYear>
{
    public void Configure(EntityTypeBuilder<FinancialYear> builder)
    {
        builder.ToTable("FinancialYears");
        builder.HasKey(fy => fy.Id);

        builder.Property(fy => fy.Name).IsRequired().HasMaxLength(100);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(fy => fy.StartDate).HasColumnType("date");
        builder.Property(fy => fy.EndDate).HasColumnType("date");
        builder.Property(fy => fy.Status).HasConversion<int>(); // Enum as int

        // Private collection
        builder.Metadata.FindNavigation(nameof(FinancialYear.Periods))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(fy => fy.Periods)
            .WithOne()
            .HasForeignKey(p => p.FinancialYearId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
