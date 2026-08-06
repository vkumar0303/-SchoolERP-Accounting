using Microsoft.EntityFrameworkCore;
using SchoolERP.Domain.Accounting;
using System.Reflection;

using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System;
using SchoolERP.Application.Interfaces;
using SchoolERP.Application.Exceptions;

using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Infrastructure.Persistence;

public class SchoolErpDbContext : DbContext, IAccountingDbContext, IFeeManagementDbContext
{
    public SchoolErpDbContext(DbContextOptions<SchoolErpDbContext> options) : base(options)
    {
    }

    public DbSet<Organization> Organizations { get; set; } = null!;
    public DbSet<Branch> Branches { get; set; } = null!;
    public DbSet<FinancialYear> FinancialYears { get; set; } = null!;
    public DbSet<AccountingPeriod> AccountingPeriods { get; set; } = null!;
    public DbSet<AccountGroup> AccountGroups { get; set; } = null!;
    public DbSet<LedgerAccount> LedgerAccounts { get; set; } = null!;
    public DbSet<Voucher> Vouchers { get; set; } = null!;
    public DbSet<JournalEntry> JournalEntries { get; set; } = null!;
    public DbSet<JournalEntryLine> JournalEntryLines { get; set; } = null!;
    public DbSet<VoucherNumberSequence> VoucherNumberSequences { get; set; } = null!;

    public DbSet<AcademicSession> AcademicSessions { get; set; } = null!;
    public DbSet<FeeHead> FeeHeads { get; set; } = null!;
    public DbSet<FeeStructure> FeeStructures { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.RelationalEventId.PendingModelChangesWarning));
        base.OnConfiguring(optionsBuilder);
    }

    // IAccountingDbContext Implementation
    public Task<Voucher?> GetVoucherAsync(Guid voucherId, CancellationToken cancellationToken = default)
    {
        return Vouchers.SingleOrDefaultAsync(v => v.Id == voucherId, cancellationToken);
    }

    public async Task<JournalEntry?> GetJournalEntryWithLinesAsync(Guid voucherId, CancellationToken cancellationToken = default)
    {
        var journal = await JournalEntries.SingleOrDefaultAsync(j => j.VoucherId == voucherId, cancellationToken);
        if (journal != null)
        {
            // EF Core will automatically fix up navigation property if we load the lines
            await JournalEntryLines.Where(l => l.JournalEntryId == journal.Id).LoadAsync(cancellationToken);
        }
        return journal;
    }

    public Task<FinancialYear?> GetFinancialYearAsync(Guid financialYearId, CancellationToken cancellationToken = default)
    {
        return FinancialYears.SingleOrDefaultAsync(fy => fy.Id == financialYearId, cancellationToken);
    }

    public Task<AccountingPeriod?> GetAccountingPeriodAsync(Guid accountingPeriodId, CancellationToken cancellationToken = default)
    {
        return AccountingPeriods.SingleOrDefaultAsync(p => p.Id == accountingPeriodId, cancellationToken);
    }

    public Task<List<LedgerAccount>> GetLedgerAccountsAsync(IEnumerable<Guid> ledgerAccountIds, CancellationToken cancellationToken = default)
    {
        return LedgerAccounts.Where(l => ledgerAccountIds.Contains(l.Id)).ToListAsync(cancellationToken);
    }

    public void AddVoucher(Voucher voucher) => Vouchers.Add(voucher);

    public void AddJournalEntry(JournalEntry journalEntry) => JournalEntries.Add(journalEntry);

    // IFeeManagementDbContext Implementation
    public Task<AcademicSession?> GetAcademicSessionAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return AcademicSessions.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public Task<FeeHead?> GetFeeHeadAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return FeeHeads.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<FeeStructure?> GetFeeStructureAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var structure = await FeeStructures.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (structure != null)
        {
            await Entry(structure).Collection(s => s.Items).LoadAsync(cancellationToken);
            await Entry(structure).Collection(s => s.Installments).LoadAsync(cancellationToken);
        }
        return structure;
    }

    public void AddAcademicSession(AcademicSession session) => AcademicSessions.Add(session);
    public void AddFeeHead(FeeHead feeHead) => FeeHeads.Add(feeHead);
    public void AddFeeStructure(FeeStructure feeStructure) => FeeStructures.Add(feeStructure);

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new AccountingConcurrencyException("The accounting record changed after it was loaded. Reload and try again.", ex);
        }
    }
}
