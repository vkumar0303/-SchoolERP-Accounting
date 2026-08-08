using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.FeeManagement;
using System.Text.Json;

namespace SchoolERP.Infrastructure.Persistence.Configurations.FeeManagement;

public class FinancialSettlementConfiguration : IEntityTypeConfiguration<FinancialSettlement>
{
    public void Configure(EntityTypeBuilder<FinancialSettlement> builder)
    {
        builder.ToTable("FinancialSettlements", "fee");
        builder.HasKey(x => x.Id);

        // Required explicitly for idempotency
        builder.HasIndex(x => x.SettlementRequestId).IsUnique();

        // Metadata
        builder.Property(x => x.CreatedFrom).HasMaxLength(50);
        builder.Property(x => x.SourceSystem).HasMaxLength(50);
        builder.Property(x => x.ExternalReference).HasMaxLength(100);

        builder.OwnsOne(x => x.ReversalReason, rr =>
        {
            rr.Property(x => x.Code).HasColumnName("ReversalReasonCode").HasMaxLength(10);
            rr.Property(x => x.Description).HasColumnName("ReversalReasonDescription").HasMaxLength(255);
        });

        // JSON serialization for PaymentMethod
        // JSON serialization for PaymentMethod using ValueConverter
        builder.Property(x => x.PaymentMethod)
            .HasConversion(
                v => JsonSerializer.Serialize(v, new JsonSerializerOptions { /* Default serialization will include Type if [JsonDerivedType] is used */ }),
                v => JsonSerializer.Deserialize<PaymentMethod>(v, new JsonSerializerOptions())!
            )
            .HasColumnType("nvarchar(max)");

        // FeeReceipt is part of FinancialSettlement (Owned entity)
        builder.OwnsOne(x => x.Receipt, r =>
        {
            r.ToTable("FeeReceipts", "fee");
            r.HasKey(x => x.Id);
            r.Property(x => x.ReceiptNumber).HasMaxLength(50).IsRequired();
            r.HasIndex(x => x.ReceiptNumber).IsUnique();
        });

        // FeeReceiptAllocations as collection
        builder.OwnsMany(x => x.Allocations, a =>
        {
            a.ToTable("FeeReceiptAllocations", "fee");
            a.HasKey(x => x.Id);
            a.Property(x => x.AllocatedAmount).HasColumnType("decimal(18,2)");
            // Link back to FinancialSettlement
            a.WithOwner().HasForeignKey(x => x.FinancialSettlementId);
        });

        // Base entity properties
        builder.Property(x => x.CreatedAt).IsRequired();
        builder.Property(x => x.UpdatedAt).IsRequired(false);
    }
}
