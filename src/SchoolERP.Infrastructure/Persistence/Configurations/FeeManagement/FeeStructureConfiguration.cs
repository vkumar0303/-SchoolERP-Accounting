using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Infrastructure.Persistence.Configurations.FeeManagement;

public class FeeStructureConfiguration : IEntityTypeConfiguration<FeeStructure>
{
    public void Configure(EntityTypeBuilder<FeeStructure> builder)
    {
        builder.ToTable("FeeStructures", "fee");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Description)
            .HasMaxLength(500);

        // Map Value Object collections? Or child entities?
        // Items are child entities.
        builder.Metadata.FindNavigation(nameof(FeeStructure.Items))
            ?.SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Items)
            .WithOne()
            .HasForeignKey("FeeStructureId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Metadata.FindNavigation(nameof(FeeStructure.Installments))
            ?.SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(x => x.Installments)
            .WithOne()
            .HasForeignKey("FeeStructureId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}

public class FeeStructureItemConfiguration : IEntityTypeConfiguration<FeeStructureItem>
{
    public void Configure(EntityTypeBuilder<FeeStructureItem> builder)
    {
        builder.ToTable("FeeStructureItems", "fee");

        builder.HasKey(x => x.Id);

        // Money Value Object mapping
        builder.ComplexProperty(x => x.Amount, a =>
        {
            a.Property(m => m.Amount).HasColumnName("AmountValue").HasColumnType("decimal(18,2)");
            a.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
        });
    }
}

public class InstallmentConfiguration : IEntityTypeConfiguration<Installment>
{
    public void Configure(EntityTypeBuilder<Installment> builder)
    {
        builder.ToTable("Installments", "fee");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.ComplexProperty(x => x.Amount, a =>
        {
            a.Property(m => m.Amount).HasColumnName("AmountValue").HasColumnType("decimal(18,2)");
            a.Property(m => m.Currency).HasColumnName("Currency").HasMaxLength(3);
        });
    }
}
