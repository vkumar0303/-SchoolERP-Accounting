using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Infrastructure.Persistence.Configurations;

public class VoucherConfiguration : IEntityTypeConfiguration<Voucher>
{
    public void Configure(EntityTypeBuilder<Voucher> builder)
    {
        builder.ToTable("Vouchers");
        builder.HasKey(v => v.Id);

        builder.Property(v => v.VoucherNumber).IsRequired().HasMaxLength(50);
        builder.Property<byte[]>("RowVersion").IsRowVersion();
        builder.Property(v => v.VoucherType).HasConversion<int>();
        builder.Property(v => v.VoucherDate).HasColumnType("date");
        builder.Property(v => v.Narration).IsRequired().HasMaxLength(2000);
        builder.Property(v => v.ReferenceNumber).HasMaxLength(100);
        builder.Property(v => v.Status).HasConversion<int>();

        builder.Property(v => v.CreatedBy).IsRequired().HasMaxLength(200);
        builder.Property(v => v.SubmittedBy).HasMaxLength(200);
        builder.Property(v => v.ApprovedBy).HasMaxLength(200);
        builder.Property(v => v.RejectedBy).HasMaxLength(200);
        builder.Property(v => v.RejectionReason).HasMaxLength(1000);
        builder.Property(v => v.CancelledBy).HasMaxLength(200);
        builder.Property(v => v.CancellationReason).HasMaxLength(1000);
        builder.Property(v => v.PostedBy).HasMaxLength(200);
        builder.Property(v => v.ReversedBy).HasMaxLength(200);
        builder.Property(v => v.ReversalReason).HasMaxLength(1000);

        builder.HasIndex(v => new { v.OrganizationId, v.FinancialYearId, v.VoucherType, v.VoucherNumber }).IsUnique();

        // Foreign keys mapping
        builder.HasOne<Organization>().WithMany().HasForeignKey(v => v.OrganizationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Branch>().WithMany().HasForeignKey(v => v.BranchId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<FinancialYear>().WithMany().HasForeignKey(v => v.FinancialYearId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<AccountingPeriod>().WithMany().HasForeignKey(v => v.AccountingPeriodId).OnDelete(DeleteBehavior.Restrict);
        
        // Reversal mapping
        builder.HasOne<Voucher>().WithMany().HasForeignKey(v => v.ReversalOfVoucherId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Voucher>().WithMany().HasForeignKey(v => v.ReversedByVoucherId).OnDelete(DeleteBehavior.Restrict);
    }
}
