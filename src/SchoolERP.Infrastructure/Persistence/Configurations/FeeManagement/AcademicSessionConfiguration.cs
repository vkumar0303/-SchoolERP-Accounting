using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Infrastructure.Persistence.Configurations.FeeManagement;

public class AcademicSessionConfiguration : IEntityTypeConfiguration<AcademicSession>
{
    public void Configure(EntityTypeBuilder<AcademicSession> builder)
    {
        builder.ToTable("AcademicSessions", "fee");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(50);
            
        builder.HasIndex(x => new { x.OrganizationId, x.Name }).IsUnique();
    }
}
