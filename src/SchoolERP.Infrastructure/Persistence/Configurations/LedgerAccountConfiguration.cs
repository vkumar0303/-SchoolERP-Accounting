using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class LedgerAccountConfiguration : IEntityTypeConfiguration<LedgerAccount>
{
    public void Configure(EntityTypeBuilder<LedgerAccount> builder)
    {
        builder.ToTable("LedgerAccounts");
        builder.HasKey(la => la.Id);

        builder.Property(la => la.AccountCode).IsRequired().HasMaxLength(50);
        builder.Property(la => la.Name).IsRequired().HasMaxLength(200);
        builder.Property(la => la.Description).HasMaxLength(500);

        builder.Property(la => la.AccountType).HasConversion<int>();
        builder.Property(la => la.AccountNature).HasConversion<int>();
        builder.Property(la => la.NormalBalance).HasConversion<int>();

        builder.HasIndex(la => new { la.OrganizationId, la.AccountCode }).IsUnique();

        builder.HasOne<AccountGroup>()
            .WithMany()
            .HasForeignKey(la => la.AccountGroupId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
