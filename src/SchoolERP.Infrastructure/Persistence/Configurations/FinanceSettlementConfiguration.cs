using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Finance;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class FinanceSettlementConfiguration : IEntityTypeConfiguration<FinancialSettlement>
{
    public void Configure(EntityTypeBuilder<FinancialSettlement> builder)
    {
        builder.ToTable("Finance_Settlements");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.RowVersion)
            .IsRowVersion();

        builder.HasIndex(x => x.SettlementRequestId)
            .IsUnique();

        builder.HasIndex(x => x.ReceiptNumber)
            .IsUnique()
            .HasFilter("[ReceiptNumber] IS NOT NULL");

        // Map PaymentMethod as JSON property with a converter since it's abstract
        // In a real production scenario, you would configure System.Text.Json polymorphic serialization.
        // We will store it as JSON string.
        builder.Property(x => x.PaymentMethod)
            .HasConversion(
                v => SerializePaymentMethod(v),
                v => DeserializePaymentMethod(v))
            .HasColumnName("PaymentMethodData");
    }

    private static string SerializePaymentMethod(PaymentMethod method)
    {
        var type = method.GetType().Name;
        var json = System.Text.Json.JsonSerializer.Serialize((object)method);
        return $"{type}|{json}";
    }

    private static PaymentMethod DeserializePaymentMethod(string data)
    {
        var parts = data.Split('|', 2);
        var typeName = parts[0];
        var json = parts[1];

        return typeName switch
        {
            "CashPayment" => System.Text.Json.JsonSerializer.Deserialize<CashPayment>(json)!,
            "UPIPayment" => System.Text.Json.JsonSerializer.Deserialize<UPIPayment>(json)!,
            "BankTransferPayment" => System.Text.Json.JsonSerializer.Deserialize<BankTransferPayment>(json)!,
            "ChequePayment" => System.Text.Json.JsonSerializer.Deserialize<ChequePayment>(json)!,
            "CardPayment" => System.Text.Json.JsonSerializer.Deserialize<CardPayment>(json)!,
            _ => throw new Exception("Unknown payment method type")
        };
    }
}

public class FinanceAllocationConfiguration : IEntityTypeConfiguration<SettlementAllocation>
{
    public void Configure(EntityTypeBuilder<SettlementAllocation> builder)
    {
        builder.ToTable("Finance_Allocations");

        builder.HasKey(x => x.Id);

        builder.HasOne<FinancialSettlement>()
            .WithMany(s => s.Allocations)
            .HasForeignKey(x => x.FinancialSettlementId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
