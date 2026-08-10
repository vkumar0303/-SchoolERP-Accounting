using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations.Accounting;

public class AccountingAuditLogConfiguration : IEntityTypeConfiguration<AccountingAuditLog>
{
    public void Configure(EntityTypeBuilder<AccountingAuditLog> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.EntityName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.EntityId).HasMaxLength(100).IsRequired();
        builder.Property(x => x.ActionType).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Actor).HasMaxLength(100).IsRequired();
        
        builder.HasIndex(x => new { x.EntityName, x.EntityId });
        builder.HasIndex(x => x.Timestamp);
    }
}
