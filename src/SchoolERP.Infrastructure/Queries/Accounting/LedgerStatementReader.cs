using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Queries.Accounting.Ledger;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using SchoolERP.Infrastructure.Persistence;

namespace SchoolERP.Infrastructure.Queries.Accounting;

public class LedgerStatementReader : ILedgerStatementReader
{
    private readonly SchoolErpDbContext _dbContext;

    public LedgerStatementReader(SchoolErpDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<LedgerStatementData> ReadStatementAsync(GetLedgerStatementQuery query, CancellationToken cancellationToken = default)
    {
        // 1. Validate Organization and LedgerAccount exist
        var ledgerAccount = await _dbContext.LedgerAccounts
            .AsNoTracking()
            .Where(l => l.Id == query.LedgerAccountId)
            .Select(l => new
            {
                l.OrganizationId,
                l.AccountCode,
                l.Name,
                AccountType = l.AccountType.ToString(),
                NormalBalance = l.NormalBalance.ToString()
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (ledgerAccount == null)
            throw new DomainException($"LedgerAccount {query.LedgerAccountId} not found.");

        if (ledgerAccount.OrganizationId != query.OrganizationId)
            throw new DomainException("LedgerAccount does not belong to the requested Organization.");

        // 2. Validate FinancialYear bounds and Ownership
        var fy = await _dbContext.FinancialYears
            .AsNoTracking()
            .Where(f => f.Id == query.FinancialYearId)
            .Select(f => new { f.OrganizationId, f.StartDate, f.EndDate })
            .FirstOrDefaultAsync(cancellationToken);

        if (fy == null)
            throw new DomainException($"FinancialYear {query.FinancialYearId} not found.");

        if (fy.OrganizationId != query.OrganizationId)
            throw new DomainException("FinancialYear does not belong to the requested Organization.");

        if (query.FromDate < fy.StartDate || query.ToDate > fy.EndDate)
            throw new DomainException("The query date range must fall entirely within the requested FinancialYear.");

        // 3. Validate Branch (if supplied)
        if (query.BranchId.HasValue)
        {
            var branchExists = await _dbContext.Branches
                .AsNoTracking()
                .AnyAsync(b => b.Id == query.BranchId.Value && b.OrganizationId == query.OrganizationId, cancellationToken);
            
            if (!branchExists)
                throw new DomainException($"Branch {query.BranchId.Value} not found or does not belong to the requested Organization.");
        }

        // Base query for eligible JournalEntryLines
        // Economic effectiveness = Posted or Reversed
        var baseQuery = _dbContext.Set<JournalEntryLine>()
            .AsNoTracking()
            .Join(_dbContext.JournalEntries.AsNoTracking(),
                line => line.JournalEntryId,
                je => je.Id,
                (line, je) => new { line, je })
            .Join(_dbContext.Set<Voucher>().AsNoTracking(),
                jeLine => jeLine.je.VoucherId,
                v => v.Id,
                (jeLine, v) => new { jeLine.line, jeLine.je, v })
            .Where(x => x.line.LedgerAccountId == query.LedgerAccountId
                     && x.je.OrganizationId == query.OrganizationId
                     && x.je.FinancialYearId == query.FinancialYearId
                     && (x.je.Status == JournalEntryStatus.Posted || x.je.Status == JournalEntryStatus.Reversed));

        if (query.BranchId.HasValue)
        {
            var branchId = query.BranchId.Value;
            baseQuery = baseQuery.Where(x => x.v.BranchId == branchId);
        }

        // 4. Calculate Opening Balance (SQL Aggregation)
        // Opening balance comprises transactions >= FY.StartDate and < query.FromDate
        var openingBalanceQuery = baseQuery
            .Where(x => x.je.JournalDate >= fy.StartDate && x.je.JournalDate < query.FromDate)
            .Select(x => x.line.DebitAmount - x.line.CreditAmount);

        var openingSignedBalance = await openingBalanceQuery.SumAsync(cancellationToken);

        // 5. Fetch Transactions (FromDate to ToDate)
        var transactionsQuery = baseQuery
            .Where(x => x.je.JournalDate >= query.FromDate && x.je.JournalDate <= query.ToDate)
            .Select(x => new LedgerTransactionData
            {
                AccountingDate = x.je.JournalDate,
                VoucherNumber = x.v.VoucherNumber,
                VoucherType = x.v.VoucherType.ToString(),
                Particulars = x.line.Description, // Using line description as Narration/Particulars
                JournalEntryId = x.je.Id,
                JournalEntryLineId = x.line.Id,
                DebitAmount = x.line.DebitAmount,
                CreditAmount = x.line.CreditAmount,
                IsReversal = x.je.ReversalOfJournalEntryId != null,
                ReversalOfJournalEntryId = x.je.ReversalOfJournalEntryId
            });

        // Deterministic ordering: Date -> VoucherNumber -> JournalId -> LineId
        var transactions = await transactionsQuery
            .OrderBy(t => t.AccountingDate)
            .ThenBy(t => t.VoucherNumber)
            .ThenBy(t => t.JournalEntryId)
            .ThenBy(t => t.JournalEntryLineId)
            .ToListAsync(cancellationToken);

        var totalDebits = transactions.Sum(t => t.DebitAmount);
        var totalCredits = transactions.Sum(t => t.CreditAmount);

        return new LedgerStatementData
        {
            LedgerAccountId = query.LedgerAccountId,
            AccountCode = ledgerAccount.AccountCode,
            AccountName = ledgerAccount.Name,
            AccountType = ledgerAccount.AccountType,
            NormalBalance = ledgerAccount.NormalBalance,
            OpeningSignedBalance = openingSignedBalance,
            TotalDebits = totalDebits,
            TotalCredits = totalCredits,
            Transactions = transactions
        };
    }
}
