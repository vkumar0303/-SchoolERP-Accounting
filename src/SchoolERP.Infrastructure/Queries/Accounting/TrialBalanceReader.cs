using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Queries.Accounting.TrialBalance;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using SchoolERP.Infrastructure.Persistence;

namespace SchoolERP.Infrastructure.Queries.Accounting;

public class TrialBalanceReader : ITrialBalanceReader
{
    private readonly SchoolErpDbContext _dbContext;

    public TrialBalanceReader(SchoolErpDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<IReadOnlyList<TrialBalanceData>> ReadTrialBalanceAsync(GetTrialBalanceQuery query, CancellationToken cancellationToken = default)
    {
        // 1. Validate Organization exists (not strictly required if FY does, but good for completeness, FY covers it below)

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

        // 4. Query All Organization Ledgers and their Group Info
        var ledgers = await (from l in _dbContext.LedgerAccounts.AsNoTracking()
                             where l.OrganizationId == query.OrganizationId
                             join g in _dbContext.AccountGroups.AsNoTracking() on l.AccountGroupId equals g.Id into gj
                             from g in gj.DefaultIfEmpty()
                             select new
                             {
                                 LedgerAccountId = l.Id,
                                 l.AccountCode,
                                 l.Name,
                                 l.AccountType,
                                 l.NormalBalance,
                                 AccountGroupId = g != null ? (Guid?)g.Id : null,
                                 AccountGroupCode = g != null ? g.Code : null,
                                 AccountGroupName = g != null ? g.Name : null
                             }).ToListAsync(cancellationToken);

        // 5. Eligible Journal Activity Query
        var eligibleJournalLines = _dbContext.Set<JournalEntryLine>()
            .AsNoTracking()
            .Join(_dbContext.JournalEntries.AsNoTracking(),
                line => line.JournalEntryId,
                je => je.Id,
                (line, je) => new { line, je })
            .Join(_dbContext.Set<Voucher>().AsNoTracking(),
                jeLine => jeLine.je.VoucherId,
                v => v.Id,
                (jeLine, v) => new { jeLine.line, jeLine.je, v })
            .Where(x => x.je.OrganizationId == query.OrganizationId
                     && x.je.FinancialYearId == query.FinancialYearId
                     && x.je.JournalDate <= query.ToDate
                     && (x.je.Status == JournalEntryStatus.Posted || x.je.Status == JournalEntryStatus.Reversed));

        if (query.BranchId.HasValue)
        {
            var branchId = query.BranchId.Value;
            eligibleJournalLines = eligibleJournalLines.Where(x => x.v.BranchId == branchId);
        }

        // 6. Aggregate Journal Activity by LedgerAccountId
        var aggregatedLines = await eligibleJournalLines
            .GroupBy(x => x.line.LedgerAccountId)
            .Select(g => new
            {
                LedgerAccountId = g.Key,
                OpeningSigned = g.Sum(x => x.je.JournalDate < query.FromDate ? x.line.Amount : 0m),
                PeriodDebits = g.Sum(x => x.je.JournalDate >= query.FromDate && x.je.JournalDate <= query.ToDate ? (x.line.Amount > 0 ? x.line.Amount : 0m) : 0m),
                PeriodCredits = g.Sum(x => x.je.JournalDate >= query.FromDate && x.je.JournalDate <= query.ToDate ? (x.line.Amount < 0 ? -x.line.Amount : 0m) : 0m)
            }).ToListAsync(cancellationToken);

        // 7. Combine Ledgers with Aggregated Data in Memory
        var data = ledgers.Select(l =>
        {
            var agg = aggregatedLines.FirstOrDefault(a => a.LedgerAccountId == l.LedgerAccountId);
            return new TrialBalanceData
            {
                LedgerAccountId = l.LedgerAccountId,
                AccountCode = l.AccountCode,
                AccountName = l.Name,
                AccountType = l.AccountType,
                NormalBalance = l.NormalBalance,
                AccountGroupId = l.AccountGroupId,
                AccountGroupCode = l.AccountGroupCode,
                AccountGroupName = l.AccountGroupName,
                OpeningSigned = agg?.OpeningSigned ?? 0m,
                PeriodDebits = agg?.PeriodDebits ?? 0m,
                PeriodCredits = agg?.PeriodCredits ?? 0m
            };
        }).ToList();

        // 8. Financial sorting: Asset -> Liability -> Equity -> Income -> Expense
        // Then by AccountGroupCode -> AccountCode -> LedgerAccountId
        var sortedData = data
            .OrderBy(d => d.AccountType switch
            {
                AccountType.Asset => 1,
                AccountType.Liability => 2,
                AccountType.Equity => 3,
                AccountType.Income => 4,
                AccountType.Expense => 5,
                _ => 6
            })
            .ThenBy(d => d.AccountGroupCode ?? string.Empty)
            .ThenBy(d => d.AccountCode)
            .ThenBy(d => d.LedgerAccountId)
            .ToList();

        return sortedData;
    }
}
