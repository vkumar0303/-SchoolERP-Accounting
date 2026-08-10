using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class JournalEntryLineConfiguration : IEntityTypeConfiguration<JournalEntryLine>
{
    public void Configure(EntityTypeBuilder<JournalEntryLine> builder)
    {
        builder.ToTable("JournalEntryLines");
        
        builder.HasKey(l => l.Id);

        builder.Property(l => l.LineNarration).IsRequired().HasMaxLength(2000);
        
        builder.Property(l => l.Amount).HasColumnType("decimal(18,2)");

        builder.Property(l => l.DimensionTags).HasMaxLength(4000);

        // Map LedgerAccount
        builder.HasOne<LedgerAccount>()
            .WithMany()
            .HasForeignKey(l => l.LedgerAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
