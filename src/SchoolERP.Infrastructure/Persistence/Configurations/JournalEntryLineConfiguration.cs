using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class JournalEntryLineConfiguration : IEntityTypeConfiguration<JournalEntryLine>
{
    public void Configure(EntityTypeBuilder<JournalEntryLine> builder)
    {
        builder.ToTable("JournalEntryLines", tb => 
        {
            tb.HasCheckConstraint("CK_JournalEntryLine_DebitCredit", 
                "(DebitAmount > 0 AND CreditAmount = 0) OR (CreditAmount > 0 AND DebitAmount = 0)");
        });
        
        builder.HasKey(l => l.Id);

        builder.Property(l => l.LineNarration).IsRequired().HasMaxLength(2000);
        
        builder.Property(l => l.DebitAmount).HasColumnType("decimal(18,2)");
        builder.Property(l => l.CreditAmount).HasColumnType("decimal(18,2)");

        builder.Property(l => l.DimensionTags).HasMaxLength(4000);

        // Map LedgerAccount
        builder.HasOne<LedgerAccount>()
            .WithMany()
            .HasForeignKey(l => l.LedgerAccountId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
