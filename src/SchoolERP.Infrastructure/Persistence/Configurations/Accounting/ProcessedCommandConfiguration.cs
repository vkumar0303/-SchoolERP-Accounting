using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations.Accounting;

public class ProcessedCommandConfiguration : IEntityTypeConfiguration<ProcessedCommand>
{
    public void Configure(EntityTypeBuilder<ProcessedCommand> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.RequestId).IsRequired().HasMaxLength(100);
        builder.HasIndex(x => x.RequestId).IsUnique();
        
        builder.Property(x => x.CommandName).IsRequired().HasMaxLength(200);
    }
}
