using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Infrastructure.Persistence.Configurations.FeeManagement;

public class FeeDemandConfiguration : IEntityTypeConfiguration<FeeDemand>
{
    public void Configure(EntityTypeBuilder<FeeDemand> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.StudentFeeAssignmentId).IsRequired();
        builder.Property(x => x.InstallmentId).IsRequired();
        builder.Property(x => x.AcademicSessionId).IsRequired();
        
        builder.Property(x => x.DemandDate).IsRequired();
        builder.Property(x => x.DueDate).IsRequired();
        
        builder.Property(x => x.DemandNumber).HasMaxLength(50);
        
        builder.Property(x => x.Status)
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        // Use ComplexProperty for value objects
        builder.ComplexProperty(x => x.BaseAmount, ba =>
        {
            ba.Property(m => m.Amount)
              .HasColumnName("BaseAmount")
              .HasPrecision(18, 4)
              .IsRequired();
            ba.Property(m => m.Currency)
              .HasColumnName("Currency")
              .HasMaxLength(3)
              .IsRequired();
        });

        // Use ComplexProperty for amount paid
        builder.ComplexProperty(x => x.AmountPaid, ap =>
        {
            ap.Property(m => m.Amount)
              .HasColumnName("AmountPaid")
              .HasPrecision(18, 4)
              .IsRequired();
            ap.Property(m => m.Currency)
              .HasColumnName("PaidCurrency") // different name to avoid conflict if any
              .HasMaxLength(3)
              .IsRequired();
        });
        
        builder.Property(x => x.RowVersion).IsRowVersion();

        // Add indices
        builder.HasIndex(x => new { x.StudentFeeAssignmentId, x.InstallmentId }).IsUnique();
        
        // Fee adjustments (Entity)
        builder.HasMany(x => x.Adjustments)
            .WithOne()
            .HasForeignKey(x => x.FeeDemandId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata.FindNavigation(nameof(FeeDemand.Adjustments))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);
    }
}

public class FeeAdjustmentConfiguration : IEntityTypeConfiguration<FeeAdjustment>
{
    public void Configure(EntityTypeBuilder<FeeAdjustment> builder)
    {
        builder.ToTable("FeeAdjustments");
        builder.HasKey(x => x.Id);
        
        builder.Property(x => x.FeeDemandId).IsRequired();
        builder.Property(x => x.Reason).HasMaxLength(200);
        
        builder.HasDiscriminator(x => x.Type)
            .HasValue<Concession>(AdjustmentType.Concession)
            .HasValue<Scholarship>(AdjustmentType.Scholarship)
            .HasValue<LateFee>(AdjustmentType.LateFee)
            .HasValue<Fine>(AdjustmentType.Fine)
            .HasValue<ManualAdjustment>(AdjustmentType.ManualAdjustment);
            
        builder.ComplexProperty(x => x.Amount, am => 
        {
            am.Property(m => m.Amount)
              .HasColumnName("Amount")
              .HasPrecision(18, 4)
              .IsRequired();
            am.Property(m => m.Currency)
              .HasColumnName("Currency")
              .HasMaxLength(3)
              .IsRequired();
        });
    }
}
