using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Infrastructure.Persistence.Configurations.FeeManagement;

public class StudentFeeAssignmentConfiguration : IEntityTypeConfiguration<StudentFeeAssignment>
{
    public void Configure(EntityTypeBuilder<StudentFeeAssignment> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.OrganizationId).IsRequired();
        builder.Property(x => x.AcademicSessionId).IsRequired();
        builder.Property(x => x.StudentId).IsRequired();
        builder.Property(x => x.FeeStructureId).IsRequired();
        
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();
            
        builder.Property(x => x.AdvanceBalance)
            .HasPrecision(18, 4)
            .IsRequired();
            
        builder.Property(x => x.CreatedAt).IsRequired();

        builder.Property(x => x.RowVersion).IsRowVersion();

        // One-to-many with FeeDemand
        builder.HasMany(x => x.Demands)
            .WithOne()
            .HasForeignKey(d => d.StudentFeeAssignmentId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Setup backing field for demands
        builder.Metadata.FindNavigation(nameof(StudentFeeAssignment.Demands))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}
