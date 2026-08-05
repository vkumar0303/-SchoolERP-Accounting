using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class AccountGroupConfiguration : IEntityTypeConfiguration<AccountGroup>
{
    public void Configure(EntityTypeBuilder<AccountGroup> builder)
    {
        builder.ToTable("AccountGroups");
        builder.HasKey(ag => ag.Id);

        builder.Property(ag => ag.Name).IsRequired().HasMaxLength(200);
        builder.Property(ag => ag.Code).IsRequired().HasMaxLength(50);
        builder.Property(ag => ag.Description).HasMaxLength(500);
        builder.Property(ag => ag.AccountType).HasConversion<int>();
        builder.Property(ag => ag.NormalBalance).HasConversion<int>();

        builder.HasIndex(ag => new { ag.OrganizationId, ag.Code }).IsUnique();

        builder.HasOne<AccountGroup>()
            .WithMany()
            .HasForeignKey(ag => ag.ParentGroupId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
