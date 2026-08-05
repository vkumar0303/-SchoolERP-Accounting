using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class OrganizationConfiguration : IEntityTypeConfiguration<Organization>
{
    public void Configure(EntityTypeBuilder<Organization> builder)
    {
        builder.ToTable("Organizations");
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Name).IsRequired().HasMaxLength(200);
        builder.Property(o => o.LegalName).HasMaxLength(200);
        builder.Property(o => o.PAN).HasMaxLength(50);
        builder.Property(o => o.GSTIN).HasMaxLength(50);
        builder.Property(o => o.Address).HasMaxLength(500);
        builder.Property(o => o.BaseCurrency).IsRequired().HasMaxLength(10);
        
        // Private collections
        builder.Metadata.FindNavigation(nameof(Organization.Branches))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
            
        builder.Metadata.FindNavigation(nameof(Organization.FinancialYears))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
            
        builder.Metadata.FindNavigation(nameof(Organization.AccountGroups))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
            
        builder.Metadata.FindNavigation(nameof(Organization.LedgerAccounts))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        // Delete behavior
        builder.HasMany(o => o.Branches)
            .WithOne()
            .HasForeignKey(b => b.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.FinancialYears)
            .WithOne()
            .HasForeignKey(fy => fy.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.AccountGroups)
            .WithOne()
            .HasForeignKey(ag => ag.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(o => o.LedgerAccounts)
            .WithOne()
            .HasForeignKey(la => la.OrganizationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
