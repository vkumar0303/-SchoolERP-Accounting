using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Infrastructure.Persistence.Configurations.FeeManagement;

public class FeeDemandNumberSequenceConfiguration : IEntityTypeConfiguration<FeeDemandNumberSequence>
{
    public void Configure(EntityTypeBuilder<FeeDemandNumberSequence> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.OrganizationId).IsRequired();
        builder.Property(x => x.AcademicSessionId).IsRequired();
        builder.Property(x => x.LastNumber).IsRequired();
        builder.Property(x => x.RowVersion).IsRowVersion();

        builder.HasIndex(x => new { x.OrganizationId, x.AcademicSessionId }).IsUnique();
    }
}
