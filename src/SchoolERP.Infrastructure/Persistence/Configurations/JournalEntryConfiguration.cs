using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class JournalEntryConfiguration : IEntityTypeConfiguration<JournalEntry>
{
    public void Configure(EntityTypeBuilder<JournalEntry> builder)
    {
        builder.ToTable("JournalEntries");
        builder.HasKey(j => j.Id);

        builder.Property(j => j.JournalDate).HasColumnType("date");
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(j => j.Status).HasConversion<int>();
        builder.Property(j => j.Description).IsRequired().HasMaxLength(2000);
        builder.Property(j => j.PostedBy).HasMaxLength(200);
        builder.Property(j => j.ReversedBy).HasMaxLength(200);

        builder.Property(j => j.SourceModule).IsRequired().HasMaxLength(100);
        builder.Property(j => j.SourceReference).IsRequired().HasMaxLength(200);
        builder.Property(j => j.EntryNumber).IsRequired().HasMaxLength(50);
        builder.HasIndex(j => j.EntryNumber).IsUnique();

        // One-to-One mapping JournalEntry -> Voucher (now optional)
        builder.HasOne<Voucher>()
            .WithOne()
            .HasForeignKey<JournalEntry>(j => j.VoucherId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
            
        builder.HasIndex(j => j.VoucherId).IsUnique().HasFilter("[VoucherId] IS NOT NULL"); // Ensure UNIQUE(JournalEntry.VoucherId) where not null

        // Foreign keys mapping
        builder.HasOne<Organization>().WithMany().HasForeignKey(j => j.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<FinancialYear>().WithMany().HasForeignKey(j => j.FinancialYearId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AccountingPeriod>().WithMany().HasForeignKey(j => j.AccountingPeriodId).OnDelete(DeleteBehavior.Restrict);

        // Reversal mapping
        builder.HasOne<JournalEntry>().WithMany().HasForeignKey(j => j.ReversalOfJournalEntryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<JournalEntry>().WithMany().HasForeignKey(j => j.ReversedByJournalEntryId).OnDelete(DeleteBehavior.Restrict);

        // Lines private collection
        builder.Metadata.FindNavigation(nameof(JournalEntry.Lines))!
            .SetPropertyAccessMode(PropertyAccessMode.Field);

        builder.HasMany(j => j.Lines)
            .WithOne()
            .HasForeignKey(l => l.JournalEntryId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
