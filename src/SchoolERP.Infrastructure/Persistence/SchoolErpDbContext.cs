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

public class SchoolErpDbContext : DbContext, IAccountingDbContext, IFeeManagementDbContext, SchoolERP.Application.Finance.Interfaces.IFinanceDbContext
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
    public DbSet<LedgerPosting> LedgerPostings { get; set; } = null!;
    public DbSet<AccountingAuditLog> AccountingAuditLogs { get; set; } = null!;
    public DbSet<ProcessedCommand> ProcessedCommands { get; set; } = null!;
    public DbSet<VoucherNumberSequence> VoucherNumberSequences { get; set; } = null!;

    public DbSet<AcademicSession> AcademicSessions { get; set; } = null!;
    public DbSet<FeeHead> FeeHeads { get; set; } = null!;
    public DbSet<FeeStructure> FeeStructures { get; set; } = null!;
    public DbSet<StudentFeeAssignment> StudentFeeAssignments { get; set; } = null!;
    public DbSet<FeeDemand> FeeDemands { get; set; } = null!;
    public DbSet<FeeDemandNumberSequence> FeeDemandNumberSequences { get; set; } = null!;
    public DbSet<FinancialSettlement> FinancialSettlements { get; set; } = null!;
    public DbSet<ReceiptNumberSequence> ReceiptNumberSequences { get; set; } = null!;

    public DbSet<SchoolERP.Domain.Finance.FinancialSettlement> FinanceSettlements { get; set; } = null!;
    public DbSet<SchoolERP.Domain.Finance.SettlementAllocation> FinanceAllocations { get; set; } = null!;
    public DbSet<ProcessedCommand> FinanceProcessedCommands { get; set; } = null!;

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

    public async Task<JournalEntry?> GetJournalEntryByIdAsync(Guid journalEntryId, CancellationToken cancellationToken = default)
    {
        var journal = await JournalEntries.SingleOrDefaultAsync(j => j.Id == journalEntryId, cancellationToken);
        if (journal != null)
        {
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

    public async Task<List<LedgerPosting>> GetLedgerPostingsAsync(Guid accountId, DateTimeOffset? startDate, DateTimeOffset? endDate, CancellationToken cancellationToken = default)
    {
        var q = LedgerPostings.AsNoTracking().Where(lp => lp.AccountId == accountId);

        if (startDate.HasValue)
            q = q.Where(lp => lp.PostingDate >= startDate.Value);
            
        if (endDate.HasValue)
            q = q.Where(lp => lp.PostingDate <= endDate.Value);

        return await q.OrderBy(lp => lp.PostingDate).ToListAsync(cancellationToken);
    }

    public void AddVoucher(Voucher voucher) => Vouchers.Add(voucher);

    public void AddJournalEntry(JournalEntry journalEntry) => JournalEntries.Add(journalEntry);
    
    public void AddLedgerPostings(IEnumerable<LedgerPosting> postings) => LedgerPostings.AddRange(postings);
    
    public void AddAuditLog(AccountingAuditLog auditLog) => AccountingAuditLogs.Add(auditLog);

    public async Task<bool> IsRequestProcessedAsync(string requestId, CancellationToken cancellationToken = default)
    {
        return await ProcessedCommands.AnyAsync(x => x.RequestId == requestId, cancellationToken);
    }

    public void AddProcessedCommand(ProcessedCommand command) => ProcessedCommands.Add(command);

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

    public async Task<StudentFeeAssignment?> GetStudentFeeAssignmentAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var assignment = await StudentFeeAssignments.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (assignment != null)
        {
            await Entry(assignment).Collection(a => a.Demands).LoadAsync(cancellationToken);
        }
        return assignment;
    }

    public Task<FeeDemandNumberSequence?> GetFeeDemandNumberSequenceAsync(Guid organizationId, Guid academicSessionId, CancellationToken cancellationToken = default)
    {
        return FeeDemandNumberSequences.SingleOrDefaultAsync(
            x => x.OrganizationId == organizationId && x.AcademicSessionId == academicSessionId, 
            cancellationToken);
    }

    public async Task<FinancialSettlement?> GetFinancialSettlementAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var settlement = await FinancialSettlements.SingleOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (settlement != null)
        {
            await Entry(settlement).Collection(s => s.Allocations).LoadAsync(cancellationToken);
            await Entry(settlement).Reference(s => s.Receipt).LoadAsync(cancellationToken);
        }
        return settlement;
    }

    public async Task<FinancialSettlement?> GetFinancialSettlementByRequestIdAsync(Guid requestId, CancellationToken cancellationToken = default)
    {
        var settlement = await FinancialSettlements.SingleOrDefaultAsync(x => x.SettlementRequestId == requestId, cancellationToken);
        if (settlement != null)
        {
            await Entry(settlement).Collection(s => s.Allocations).LoadAsync(cancellationToken);
            await Entry(settlement).Reference(s => s.Receipt).LoadAsync(cancellationToken);
        }
        return settlement;
    }

    public async Task<List<FinancialSettlement>> GetFinancialSettlementsByOriginalIdAsync(Guid originalSettlementId, CancellationToken cancellationToken = default)
    {
        var settlements = await FinancialSettlements.Where(x => x.OriginalSettlementId == originalSettlementId).ToListAsync(cancellationToken);
        foreach (var settlement in settlements)
        {
            await Entry(settlement).Collection(s => s.Allocations).LoadAsync(cancellationToken);
            await Entry(settlement).Reference(s => s.Receipt).LoadAsync(cancellationToken);
        }
        return settlements;
    }

    public Task<ReceiptNumberSequence?> GetReceiptNumberSequenceAsync(Guid organizationId, Guid academicSessionId, CancellationToken cancellationToken = default)
    {
        return ReceiptNumberSequences.SingleOrDefaultAsync(
            x => x.OrganizationId == organizationId && x.AcademicSessionId == academicSessionId, 
            cancellationToken);
    }

    public Task<List<FeeDemand>> GetFeeDemandsByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default)
    {
        return FeeDemands.Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
    }

    public async Task<List<FeeDemand>> GetOutstandingDemandsForStudentAsync(Guid studentId, Guid academicSessionId, CancellationToken cancellationToken = default)
    {
        var assignmentIds = await StudentFeeAssignments
            .Where(a => a.StudentId == studentId && a.AcademicSessionId == academicSessionId)
            .Select(a => a.Id)
            .ToListAsync(cancellationToken);
            
        var demands = await FeeDemands
            .Include(d => d.Adjustments)
            .Where(d => assignmentIds.Contains(d.StudentFeeAssignmentId))
            .ToListAsync(cancellationToken);
            
        return demands.Where(d => d.GetOutstandingAmount().Amount > 0).ToList();
    }

    public void AddStudentFeeAssignment(StudentFeeAssignment assignment) => StudentFeeAssignments.Add(assignment);
    public void AddFeeDemandNumberSequence(FeeDemandNumberSequence sequence) => FeeDemandNumberSequences.Add(sequence);
    public void AddFinancialSettlement(FinancialSettlement settlement) => FinancialSettlements.Add(settlement);
    public void AddReceiptNumberSequence(ReceiptNumberSequence sequence) => ReceiptNumberSequences.Add(sequence);

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        // Fix for DDD collection inserts with client-generated IDs
        // EF Core detects new items in collections as Modified if their ID is not empty.
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Modified)
            {
                var rowVersionProp = entry.Metadata.FindProperty("RowVersion");
                if (rowVersionProp != null)
                {
                    var rowVersion = entry.Property("RowVersion").CurrentValue as byte[];
                    if (rowVersion != null && rowVersion.Length == 0)
                    {
                        entry.State = EntityState.Added;
                    }
                }
            }
        }

        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var entityNames = string.Join(", ", ex.Entries.Select(e => e.Entity.GetType().Name));
            throw new AccountingConcurrencyException($"The accounting record changed after it was loaded. Failed entities: {entityNames}. Reload and try again.", ex);
        }
    }
}
