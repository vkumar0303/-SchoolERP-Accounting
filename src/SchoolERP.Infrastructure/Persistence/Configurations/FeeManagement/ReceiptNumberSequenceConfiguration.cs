using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Infrastructure.Persistence.Configurations.FeeManagement;

public class ReceiptNumberSequenceConfiguration : IEntityTypeConfiguration<ReceiptNumberSequence>
{
    public void Configure(EntityTypeBuilder<ReceiptNumberSequence> builder)
    {
        builder.ToTable("ReceiptNumberSequences", "fee");
        builder.HasKey(x => x.Id);

        // Required for concurrency
        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        // One sequence per Session per Org
        builder.HasIndex(x => new { x.OrganizationId, x.AcademicSessionId }).IsUnique();

        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired(false);
    }
}
