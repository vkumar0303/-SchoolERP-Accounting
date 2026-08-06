using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Queries.Accounting.Ledger;
using SchoolERP.Application.Queries.Accounting.ProfitAndLoss;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using SchoolERP.Infrastructure.Persistence;

namespace SchoolERP.Infrastructure.Queries.Accounting;

public class ProfitAndLossReader : IProfitAndLossReader
{
    private readonly SchoolErpDbContext _dbContext;

    public ProfitAndLossReader(SchoolErpDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<ProfitAndLossDto> GetProfitAndLossAsync(GetProfitAndLossQuery query, CancellationToken cancellationToken)
    {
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

        if (query.BranchId.HasValue)
        {
            var branchExists = await _dbContext.Branches
                .AsNoTracking()
                .AnyAsync(b => b.Id == query.BranchId.Value && b.OrganizationId == query.OrganizationId, cancellationToken);
            
            if (!branchExists)
                throw new DomainException($"Branch {query.BranchId.Value} not found or does not belong to the requested Organization.");
        }

        // 1. Fetch relevant AccountGroups (Income, Expense)
        var groups = await _dbContext.AccountGroups
            .AsNoTracking()
            .Where(g => g.OrganizationId == query.OrganizationId && (g.AccountType == AccountType.Income || g.AccountType == AccountType.Expense))
            .ToListAsync(cancellationToken);

        // 2. Fetch relevant LedgerAccounts
        var ledgers = await _dbContext.LedgerAccounts
            .AsNoTracking()
            .Where(l => l.OrganizationId == query.OrganizationId && (l.AccountType == AccountType.Income || l.AccountType == AccountType.Expense))
            .ToListAsync(cancellationToken);

        // 3. Eligible Journal Activity Query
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
                     && x.je.JournalDate >= query.FromDate
                     && x.je.JournalDate <= query.ToDate
                     && (x.je.Status == JournalEntryStatus.Posted || x.je.Status == JournalEntryStatus.Reversed));

        if (query.BranchId.HasValue)
        {
            var branchId = query.BranchId.Value;
            eligibleJournalLines = eligibleJournalLines.Where(x => x.v.BranchId == branchId);
        }

        // 4. Aggregate by LedgerAccountId (Income and Expense types only via join below, but we can just group everything eligible and join in memory)
        var aggregatedLines = await eligibleJournalLines
            .GroupBy(x => x.line.LedgerAccountId)
            .Select(g => new
            {
                LedgerAccountId = g.Key,
                PeriodDebits = g.Sum(x => x.line.DebitAmount),
                PeriodCredits = g.Sum(x => x.line.CreditAmount)
            }).ToListAsync(cancellationToken);

        var aggDict = aggregatedLines.ToDictionary(a => a.LedgerAccountId);

        // 5. Assembly: Transform Ledgers to DTOs
        var accountDtos = new List<ProfitAndLossAccountDto>();
        foreach (var l in ledgers)
        {
            decimal periodDebits = 0;
            decimal periodCredits = 0;
            if (aggDict.TryGetValue(l.Id, out var agg))
            {
                periodDebits = agg.PeriodDebits;
                periodCredits = agg.PeriodCredits;
            }

            if (!query.IncludeZeroActivityAccounts && periodDebits == 0 && periodCredits == 0)
                continue;

            decimal contribution = l.AccountType == AccountType.Income 
                ? periodCredits - periodDebits 
                : periodDebits - periodCredits;

            decimal signedBalance = periodDebits - periodCredits; // Standard signed balance
            var balanceSide = signedBalance > 0 ? AccountingBalanceSide.Debit 
                            : signedBalance < 0 ? AccountingBalanceSide.Credit 
                            : AccountingBalanceSide.Zero;

            accountDtos.Add(new ProfitAndLossAccountDto
            {
                LedgerAccountId = l.Id,
                AccountCode = l.AccountCode,
                AccountName = l.Name,
                AccountType = l.AccountType,
                NormalBalance = l.NormalBalance,
                PeriodDebits = periodDebits,
                PeriodCredits = periodCredits,
                Contribution = contribution,
                Balance = new AccountingBalanceDto(Math.Abs(signedBalance), balanceSide)
            });
        }

        // 6. Build the Tree
        var childrenByParentId = groups.Where(g => g.ParentGroupId.HasValue)
                                       .GroupBy(g => g.ParentGroupId!.Value)
                                       .ToDictionary(g => g.Key, g => g.ToList());
        var accountsByGroupId = ledgers.GroupBy(l => l.AccountGroupId)
                                       .ToDictionary(g => g.Key, g => g.Select(l => l.Id).ToHashSet());

        var accountDtoDict = accountDtos.ToDictionary(a => a.LedgerAccountId);
        var ungroupedIncome = new List<ProfitAndLossAccountDto>();
        var ungroupedExpense = new List<ProfitAndLossAccountDto>();

        // (No ungrouped accounts, since every ledger account belongs to an AccountGroup)

        // Helper to build group tree
        ProfitAndLossGroupDto? BuildGroup(AccountGroup group, HashSet<Guid> visited)
        {
            if (!visited.Add(group.Id))
                throw new DomainException("Cycle detected in AccountGroup hierarchy.");

            var childGroups = new List<ProfitAndLossGroupDto>();
            if (childrenByParentId.TryGetValue(group.Id, out var children))
            {
                foreach (var child in children.OrderBy(c => c.Code).ThenBy(c => c.Name).ThenBy(c => c.Id))
                {
                    var builtChild = BuildGroup(child, visited);
                    if (builtChild != null)
                        childGroups.Add(builtChild);
                }
            }

            var directAccounts = new List<ProfitAndLossAccountDto>();
            if (accountsByGroupId.TryGetValue(group.Id, out var accountIds))
            {
                foreach (var accId in accountIds)
                {
                    if (accountDtoDict.TryGetValue(accId, out var accDto))
                        directAccounts.Add(accDto);
                }
            }

            if (!query.IncludeZeroActivityAccounts && directAccounts.Count == 0 && childGroups.Count == 0)
                return null; // Exclude empty group

            directAccounts = directAccounts.OrderBy(a => a.AccountCode).ThenBy(a => a.AccountName).ThenBy(a => a.LedgerAccountId).ToList();

            decimal groupTotal = directAccounts.Sum(a => a.Contribution) + childGroups.Sum(g => g.GroupTotal);

            return new ProfitAndLossGroupDto
            {
                GroupId = group.Id,
                GroupCode = group.Code,
                GroupName = group.Name,
                SubGroups = childGroups,
                Accounts = directAccounts,
                GroupTotal = groupTotal
            };
        }

        var rootIncomeGroups = new List<ProfitAndLossGroupDto>();
        var rootExpenseGroups = new List<ProfitAndLossGroupDto>();

        var rootGroups = groups.Where(g => !g.ParentGroupId.HasValue)
                               .OrderBy(g => g.Code).ThenBy(g => g.Name).ThenBy(g => g.Id);

        foreach (var root in rootGroups)
        {
            var visited = new HashSet<Guid>();
            var builtRoot = BuildGroup(root, visited);
            if (builtRoot != null)
            {
                if (root.AccountType == AccountType.Income) rootIncomeGroups.Add(builtRoot);
                else if (root.AccountType == AccountType.Expense) rootExpenseGroups.Add(builtRoot);
            }
        }

        ungroupedIncome = ungroupedIncome.OrderBy(a => a.AccountCode).ThenBy(a => a.AccountName).ThenBy(a => a.LedgerAccountId).ToList();
        ungroupedExpense = ungroupedExpense.OrderBy(a => a.AccountCode).ThenBy(a => a.AccountName).ThenBy(a => a.LedgerAccountId).ToList();

        decimal totalIncome = rootIncomeGroups.Sum(g => g.GroupTotal) + ungroupedIncome.Sum(a => a.Contribution);
        decimal totalExpense = rootExpenseGroups.Sum(g => g.GroupTotal) + ungroupedExpense.Sum(a => a.Contribution);

        decimal netResultSigned = totalIncome - totalExpense;
        ProfitAndLossResultType resultType = netResultSigned > 0 ? ProfitAndLossResultType.Profit 
                                           : netResultSigned < 0 ? ProfitAndLossResultType.Loss 
                                           : ProfitAndLossResultType.BreakEven;

        return new ProfitAndLossDto
        {
            OrganizationId = query.OrganizationId,
            FinancialYearId = query.FinancialYearId,
            FromDate = query.FromDate,
            ToDate = query.ToDate,
            BranchId = query.BranchId,
            Income = new ProfitAndLossSectionDto
            {
                RootGroups = rootIncomeGroups,
                UngroupedAccounts = ungroupedIncome,
                SectionTotal = totalIncome
            },
            Expense = new ProfitAndLossSectionDto
            {
                RootGroups = rootExpenseGroups,
                UngroupedAccounts = ungroupedExpense,
                SectionTotal = totalExpense
            },
            TotalIncome = totalIncome,
            TotalExpense = totalExpense,
            ResultType = resultType,
            NetAmount = Math.Abs(netResultSigned)
        };
    }
}
