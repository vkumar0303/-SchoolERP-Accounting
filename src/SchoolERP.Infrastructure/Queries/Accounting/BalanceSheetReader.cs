using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Queries.Accounting.BalanceSheet;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using SchoolERP.Infrastructure.Persistence;

namespace SchoolERP.Application.Queries.Accounting;

public class BalanceSheetReader : IBalanceSheetReader
{
    private readonly SchoolErpDbContext _dbContext;

    public BalanceSheetReader(SchoolErpDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<BalanceSheetDto> GetBalanceSheetAsync(GetBalanceSheetQuery query, CancellationToken cancellationToken = default)
    {
        var org = await _dbContext.Set<SchoolERP.Domain.Accounting.Organization>()
            .Include(o => o.FinancialYears)
            .AsNoTracking()
            .FirstOrDefaultAsync(o => o.Id == query.OrganizationId, cancellationToken);
            
        if (org == null) throw new SchoolERP.Domain.Shared.DomainException("Organization not found");
        var fy = org.FinancialYears.FirstOrDefault(f => f.Id == query.FinancialYearId);
        if (fy == null) throw new SchoolERP.Domain.Shared.DomainException("Financial Year not found");
        
        var fyStartDate = fy.StartDate;

        // 1. Fetch All Ledgers
        var ledgers = await _dbContext.Set<LedgerAccount>()
            .AsNoTracking()
            .Where(x => x.OrganizationId == query.OrganizationId)
            .ToListAsync(cancellationToken);

        // 2. Fetch All Account Groups
        var groups = await _dbContext.Set<AccountGroup>()
            .AsNoTracking()
            .Where(x => x.OrganizationId == query.OrganizationId)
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
                     && x.je.JournalDate <= query.AsOfDate
                     && (x.je.Status == JournalEntryStatus.Posted || x.je.Status == JournalEntryStatus.Reversed));

        if (query.BranchId.HasValue)
        {
            var branchId = query.BranchId.Value;
            eligibleJournalLines = eligibleJournalLines.Where(x => x.v.BranchId == branchId);
        }

        // 4. Aggregate Journal Activity by LedgerAccountId
        var aggregatedLines = await eligibleJournalLines
            .GroupBy(x => x.line.LedgerAccountId)
            .Select(g => new
            {
                LedgerAccountId = g.Key,
                OpeningSigned = g.Sum(x => x.je.JournalDate < fyStartDate ? x.line.Amount : 0m),
                PeriodDebits = g.Sum(x => x.je.JournalDate >= fyStartDate && x.je.JournalDate <= query.AsOfDate ? (x.line.Amount > 0 ? x.line.Amount : 0m) : 0m),
                PeriodCredits = g.Sum(x => x.je.JournalDate >= fyStartDate && x.je.JournalDate <= query.AsOfDate ? (x.line.Amount < 0 ? -x.line.Amount : 0m) : 0m)
            }).ToListAsync(cancellationToken);

        // 5. Build DTOs for each Ledger Account
        var accountDtos = new List<BalanceSheetAccountDto>();
        decimal totalIncomeDebits = 0m;
        decimal totalIncomeCredits = 0m;
        decimal totalExpenseDebits = 0m;
        decimal totalExpenseCredits = 0m;

        foreach (var l in ledgers)
        {
            var agg = aggregatedLines.FirstOrDefault(a => a.LedgerAccountId == l.Id);
            
            decimal openingSigned = agg?.OpeningSigned ?? 0m;
            decimal periodDebits = agg?.PeriodDebits ?? 0m;
            decimal periodCredits = agg?.PeriodCredits ?? 0m;

            if (!query.IncludeZeroBalanceAccounts && openingSigned == 0 && periodDebits == 0 && periodCredits == 0)
                continue;

            decimal signedBalance = openingSigned + periodDebits - periodCredits;

            if (l.AccountType == AccountType.Income)
            {
                totalIncomeDebits += (openingSigned > 0 ? openingSigned : 0) + periodDebits;
                totalIncomeCredits += (openingSigned < 0 ? -openingSigned : 0) + periodCredits;
            }
            else if (l.AccountType == AccountType.Expense)
            {
                totalExpenseDebits += (openingSigned > 0 ? openingSigned : 0) + periodDebits;
                totalExpenseCredits += (openingSigned < 0 ? -openingSigned : 0) + periodCredits;
            }
            else
            {
                accountDtos.Add(new BalanceSheetAccountDto
                {
                    AccountId = l.Id,
                    AccountCode = l.AccountCode,
                    AccountName = l.Name,
                    AccountType = l.AccountType,
                    NormalBalance = l.NormalBalance,
                    Balance = AccountingBalanceHelper.ConvertToBalanceDto(signedBalance),
                    Contribution = l.AccountType == AccountType.Asset ? signedBalance : -signedBalance
                });
            }
        }

        // 6. Current Year Profit
        decimal netIncomeSigned = totalIncomeDebits - totalIncomeCredits;
        decimal netExpenseSigned = totalExpenseDebits - totalExpenseCredits;
        
        // P&L logic: net result signed = (income credits - income debits) - (expense debits - expense credits)
        // Here, totalIncomeDebits - totalIncomeCredits = signed balance (debits positive, credits negative)
        // So Income Contribution = -netIncomeSigned
        // Expense Contribution = netExpenseSigned
        // Profit = Income Contribution - Expense Contribution
        // Profit = (-netIncomeSigned) - netExpenseSigned = -(netIncomeSigned + netExpenseSigned)
        decimal netResultContribution = -(netIncomeSigned + netExpenseSigned);
        // We persist it as Equity (Normal Credit). So Contribution = netResultContribution.
        // And the Signed Balance (where Debit is positive) = -Contribution.
        decimal cyProfitSigned = -netResultContribution;

        var cyProfitAccount = new BalanceSheetAccountDto
        {
            AccountId = Guid.Empty, // Synthetic
            AccountCode = "CYP",
            AccountName = "Current Year Profit",
            AccountType = AccountType.Equity,
            NormalBalance = NormalBalance.Credit,
            Balance = AccountingBalanceHelper.ConvertToBalanceDto(cyProfitSigned),
            Contribution = netResultContribution
        };

        // 7. Build the Tree
        var childrenByParentId = groups.Where(g => g.ParentGroupId.HasValue)
                                       .GroupBy(g => g.ParentGroupId!.Value)
                                       .ToDictionary(g => g.Key, g => g.ToList());

        var accountsByGroupId = ledgers.GroupBy(l => l.AccountGroupId)
                                       .ToDictionary(g => g.Key, g => g.Select(l => l.Id).ToHashSet());

        var accountDtoDict = accountDtos.ToDictionary(a => a.AccountId);
        
        // Add CYP to a "Root Equity" group conceptually, or just as an ungrouped account if we don't have a place for it.
        var ungroupedEquity = new List<BalanceSheetAccountDto> { cyProfitAccount };

        BalanceSheetGroupDto? BuildGroup(AccountGroup group, HashSet<Guid> visited)
        {
            if (!visited.Add(group.Id))
                throw new DomainException("Cycle detected in AccountGroup hierarchy.");

            var childGroups = new List<BalanceSheetGroupDto>();
            if (childrenByParentId.TryGetValue(group.Id, out var children))
            {
                foreach (var child in children.OrderBy(c => c.Code).ThenBy(c => c.Name).ThenBy(c => c.Id))
                {
                    var builtChild = BuildGroup(child, visited);
                    if (builtChild != null)
                        childGroups.Add(builtChild);
                }
            }

            var directAccounts = new List<BalanceSheetAccountDto>();
            if (accountsByGroupId.TryGetValue(group.Id, out var accountIds))
            {
                foreach (var accId in accountIds)
                {
                    if (accountDtoDict.TryGetValue(accId, out var accDto))
                        directAccounts.Add(accDto);
                }
            }

            if (!query.IncludeZeroBalanceAccounts && directAccounts.Count == 0 && childGroups.Count == 0)
                return null;

            directAccounts = directAccounts.OrderBy(a => a.AccountCode).ThenBy(a => a.AccountName).ThenBy(a => a.AccountId).ToList();

            decimal groupTotal = directAccounts.Sum(a => a.Contribution) + childGroups.Sum(g => g.GroupTotal);

            return new BalanceSheetGroupDto
            {
                GroupId = group.Id,
                GroupCode = group.Code,
                GroupName = group.Name,
                SubGroups = childGroups,
                Accounts = directAccounts,
                GroupTotal = groupTotal
            };
        }

        var rootAssetGroups = new List<BalanceSheetGroupDto>();
        var rootLiabilityGroups = new List<BalanceSheetGroupDto>();
        var rootEquityGroups = new List<BalanceSheetGroupDto>();

        var rootGroups = groups.Where(g => !g.ParentGroupId.HasValue)
                               .OrderBy(g => g.Code).ThenBy(g => g.Name).ThenBy(g => g.Id);

        foreach (var root in rootGroups)
        {
            var visited = new HashSet<Guid>();
            var builtRoot = BuildGroup(root, visited);
            if (builtRoot != null)
            {
                if (root.AccountType == AccountType.Asset) rootAssetGroups.Add(builtRoot);
                else if (root.AccountType == AccountType.Liability) rootLiabilityGroups.Add(builtRoot);
                else if (root.AccountType == AccountType.Equity) rootEquityGroups.Add(builtRoot);
            }
        }

        decimal totalAssets = rootAssetGroups.Sum(g => g.GroupTotal);
        decimal totalLiabilities = rootLiabilityGroups.Sum(g => g.GroupTotal);
        decimal totalEquity = rootEquityGroups.Sum(g => g.GroupTotal) + cyProfitAccount.Contribution;

        decimal totalLiabilitiesAndEquity = totalLiabilities + totalEquity;
        decimal difference = totalAssets - totalLiabilitiesAndEquity;
        bool isBalanced = difference == 0;

        return new BalanceSheetDto
        {
            Assets = new BalanceSheetSectionDto
            {
                RootGroups = rootAssetGroups,
                SectionTotal = totalAssets
            },
            Liabilities = new BalanceSheetSectionDto
            {
                RootGroups = rootLiabilityGroups,
                SectionTotal = totalLiabilities
            },
            Equity = new BalanceSheetSectionDto
            {
                RootGroups = rootEquityGroups.Concat(new[] 
                {
                    // For UI neatness, we can create a synthetic group or just keep it in ungrouped? 
                    // Wait, the DTO for BalanceSheetSectionDto only has RootGroups. We should add UngroupedAccounts to it!
                    new BalanceSheetGroupDto
                    {
                        GroupId = Guid.Empty,
                        GroupCode = "CYP-GROUP",
                        GroupName = "Current Year Earnings",
                        Accounts = new[] { cyProfitAccount },
                        GroupTotal = cyProfitAccount.Contribution
                    }
                }).ToList(),
                SectionTotal = totalEquity
            },
            TotalAssets = totalAssets,
            TotalLiabilitiesAndEquity = totalLiabilitiesAndEquity,
            IsBalanced = isBalanced,
            AccountingEquationSatisfied = isBalanced,
            Difference = difference
        };
    }
}
