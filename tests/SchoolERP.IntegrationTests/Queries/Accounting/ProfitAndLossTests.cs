using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Queries.Accounting.Ledger;
using SchoolERP.Application.Queries.Accounting.ProfitAndLoss;
using SchoolERP.Application.Queries.Accounting.TrialBalance;
using SchoolERP.Domain.Accounting;
using SchoolERP.Infrastructure.Persistence;
using SchoolERP.Infrastructure.Queries.Accounting;
using Xunit;

namespace SchoolERP.IntegrationTests.Queries.Accounting;

public class ProfitAndLossTests : IAsyncLifetime
{
    private readonly string _databaseName;
    private readonly string _connectionString;
    private SchoolErpDbContext _dbContext = null!;
    private ProfitAndLossReader _reader = null!;
    private TrialBalanceReader _tbReader = null!;

    private DateOnly _startDate = new(2026, 5, 1);
    private DateOnly _endDate = new(2027, 3, 31);
    private DateOnly _inPeriodDate = new(2026, 5, 10);
    private DateOnly _prePeriodDate = new(2026, 4, 10);
    
    private Organization _org = null!;
    private FinancialYear _fy = null!;
    private Branch _branch = null!;
    private AccountingPeriod _period = null!;
    private AccountingPeriod _prePeriod = null!;
    private AccountGroup _incomeGroup = null!;
    private AccountGroup _expenseGroup = null!;
    private LedgerAccount _tuitionIncomeAccount = null!;
    private LedgerAccount _transportIncomeAccount = null!;
    private LedgerAccount _salaryExpenseAccount = null!;
    private LedgerAccount _electricityExpenseAccount = null!;
    private LedgerAccount _cashAccount = null!;

    public ProfitAndLossTests()
    {
        _databaseName = $"SchoolERP_ProfitAndLossTest_{Guid.NewGuid()}";
        _connectionString = $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true";
    }

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<SchoolErpDbContext>()
            .UseSqlServer(_connectionString)
            .Options;

        _dbContext = new SchoolErpDbContext(options);
        await _dbContext.Database.MigrateAsync();
        
        _reader = new ProfitAndLossReader(_dbContext);
        _tbReader = new TrialBalanceReader(_dbContext);

        await SetupBasicInfrastructureAsync();
    }

    public async Task DisposeAsync()
    {
        if (_dbContext != null)
        {
            await _dbContext.Database.EnsureDeletedAsync();
            await _dbContext.DisposeAsync();
        }
    }

    private async Task SetupBasicInfrastructureAsync()
    {
        _org = new Organization("P&L Test Org");
        _branch = new Branch(_org.Id, "Main Branch", "MB01");
        _fy = _org.AddFinancialYear("2026", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        _prePeriod = _fy.AddPeriod("Apr", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));
        _period = _fy.AddPeriod("May", new DateOnly(2026, 5, 1), new DateOnly(2026, 5, 31));

        var assetGroup = _org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        _cashAccount = _org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);
        
        _incomeGroup = _org.AddRootAccountGroup("4000", "Income", null, AccountType.Income);
        _tuitionIncomeAccount = _org.AddLedgerAccount(_incomeGroup, "4001", "Tuition Income", null, false, true);

        var childIncomeGroup = _org.AddChildAccountGroup(_incomeGroup, "4100", "Child Income", null);
        var grandchildIncomeGroup = _org.AddChildAccountGroup(childIncomeGroup, "4110", "Grandchild Income", null);
        _transportIncomeAccount = _org.AddLedgerAccount(grandchildIncomeGroup, "4111", "Transport Income", null, false, true);

        _expenseGroup = _org.AddRootAccountGroup("5000", "Expenses", null, AccountType.Expense);
        _salaryExpenseAccount = _org.AddLedgerAccount(_expenseGroup, "5001", "Salary Expense", null, false, true);
        _electricityExpenseAccount = _org.AddLedgerAccount(_expenseGroup, "5002", "Electricity Expense", null, false, true);

        _dbContext.Organizations.Add(_org);
        _dbContext.Branches.Add(_branch);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();
    }

    private Voucher CreateVoucher(string vNo, DateOnly date, Branch? branch = null, AccountingPeriod? period = null)
    {
        var voucher = new Voucher(_org, _fy, period ?? _period, vNo, VoucherType.Journal, date, "Test", "user1", branch ?? _branch);
        voucher.Submit("user1");
        voucher.Approve("user2");
        _dbContext.Vouchers.Add(voucher);
        return voucher;
    }

    private JournalEntry PostJournal(Voucher voucher, Action<JournalEntry> configureLines)
    {
        var je = JournalEntry.CreateFromVoucher(voucher, "Test Journal");
        configureLines(je);
        je.Finalize(_fy, voucher.AccountingPeriodId == _period.Id ? _period : _prePeriod);
        
        var postingService = new AccountingPostingService();
        var accounts = new[] { _cashAccount, _tuitionIncomeAccount, _transportIncomeAccount, _salaryExpenseAccount, _electricityExpenseAccount };
        postingService.Post(voucher, je, _fy, voucher.AccountingPeriodId == _period.Id ? _period : _prePeriod, accounts, "user1");
        
        _dbContext.JournalEntries.Add(je);
        _dbContext.SaveChanges();
        return je;
    }

    [Fact]
    public async Task EmptyPL_ReturnsZeros()
    {
        var query = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate, null, false);
        var result = await _reader.GetProfitAndLossAsync(query, CancellationToken.None);

        Assert.Equal(0, result.TotalIncome);
        Assert.Equal(0, result.TotalExpense);
        Assert.Equal(0, result.NetAmount);
        Assert.Equal(ProfitAndLossResultType.BreakEven, result.ResultType);
        Assert.Empty(result.Income.RootGroups);
        Assert.Empty(result.Expense.RootGroups);
    }

    [Fact]
    public async Task EmptyPL_WithIncludeZeroActivity_ReturnsStructure()
    {
        var query = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate, null, true);
        var result = await _reader.GetProfitAndLossAsync(query, CancellationToken.None);

        Assert.Single(result.Income.RootGroups);
        Assert.Single(result.Expense.RootGroups);
        
        var incGroup = result.Income.RootGroups.First();
        Assert.Equal("Income", incGroup.GroupName);
        Assert.Single(incGroup.Accounts); // Tuition Income
        Assert.Single(incGroup.SubGroups); // Child Income -> Grandchild Income -> Transport Income
    }

    [Fact]
    public async Task BasicIncome_ReturnsNetProfit()
    {
        var voucher = CreateVoucher("V01", _inPeriodDate);
        PostJournal(voucher, je =>
        {
            je.AddDebitLine(_cashAccount, 1000m, "desc");
            je.AddCreditLine(_tuitionIncomeAccount, 1000m, "desc");
        });

        var query = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate);
        var result = await _reader.GetProfitAndLossAsync(query, CancellationToken.None);

        Assert.Equal(1000m, result.TotalIncome);
        Assert.Equal(0m, result.TotalExpense);
        Assert.Equal(1000m, result.NetAmount);
        Assert.Equal(ProfitAndLossResultType.Profit, result.ResultType);

        var acc = result.Income.RootGroups.Single().Accounts.Single();
        Assert.Equal(1000m, acc.PeriodCredits);
        Assert.Equal(0m, acc.PeriodDebits);
        Assert.Equal(1000m, acc.Contribution);
        Assert.Equal(1000m, acc.Balance.Amount);
        Assert.Equal(AccountingBalanceSide.Credit, acc.Balance.Side);
        Assert.False(acc.IsAbnormalBalance);
    }

    [Fact]
    public async Task BasicExpense_ReturnsNetLoss()
    {
        var voucher = CreateVoucher("V01", _inPeriodDate);
        PostJournal(voucher, je =>
        {
            je.AddDebitLine(_salaryExpenseAccount, 800m, "desc");
            je.AddCreditLine(_cashAccount, 800m, "desc");
        });

        var query = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate);
        var result = await _reader.GetProfitAndLossAsync(query, CancellationToken.None);

        Assert.Equal(0m, result.TotalIncome);
        Assert.Equal(800m, result.TotalExpense);
        Assert.Equal(800m, result.NetAmount);
        Assert.Equal(ProfitAndLossResultType.Loss, result.ResultType);

        var acc = result.Expense.RootGroups.Single().Accounts.Single();
        Assert.Equal(800m, acc.PeriodDebits);
        Assert.Equal(0m, acc.PeriodCredits);
        Assert.Equal(800m, acc.Contribution);
        Assert.Equal(AccountingBalanceSide.Debit, acc.Balance.Side);
        Assert.False(acc.IsAbnormalBalance);
    }

    [Fact]
    public async Task BreakEven_ReturnsZero()
    {
        var v1 = CreateVoucher("V01", _inPeriodDate);
        PostJournal(v1, je =>
        {
            je.AddDebitLine(_cashAccount, 500m, "desc");
            je.AddCreditLine(_tuitionIncomeAccount, 500m, "desc");
        });
        
        var v2 = CreateVoucher("V02", _inPeriodDate);
        PostJournal(v2, je =>
        {
            je.AddDebitLine(_salaryExpenseAccount, 500m, "desc");
            je.AddCreditLine(_cashAccount, 500m, "desc");
        });

        var query = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate);
        var result = await _reader.GetProfitAndLossAsync(query, CancellationToken.None);

        Assert.Equal(500m, result.TotalIncome);
        Assert.Equal(500m, result.TotalExpense);
        Assert.Equal(0m, result.NetAmount);
        Assert.Equal(ProfitAndLossResultType.BreakEven, result.ResultType);
    }

    [Fact]
    public async Task AbnormalIncome_IsFlagged_AndReducesTotalIncome()
    {
        var v1 = CreateVoucher("V01", _inPeriodDate);
        PostJournal(v1, je =>
        {
            je.AddDebitLine(_tuitionIncomeAccount, 600m, "desc"); // Dr Income (Refund)
            je.AddCreditLine(_cashAccount, 600m, "desc");
        });
        
        var v2 = CreateVoucher("V02", _inPeriodDate);
        PostJournal(v2, je =>
        {
            je.AddDebitLine(_cashAccount, 100m, "desc");
            je.AddCreditLine(_transportIncomeAccount, 100m, "desc");
        });

        var query = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate);
        var result = await _reader.GetProfitAndLossAsync(query, CancellationToken.None);

        Assert.Equal(-500m, result.TotalIncome);
        Assert.Equal(0m, result.TotalExpense);
        Assert.Equal(500m, result.NetAmount);
        Assert.Equal(ProfitAndLossResultType.Loss, result.ResultType);

        var tuitionAcc = result.Income.RootGroups.Single().Accounts.Single();
        Assert.Equal(600m, tuitionAcc.PeriodDebits);
        Assert.Equal(0m, tuitionAcc.PeriodCredits);
        Assert.Equal(-600m, tuitionAcc.Contribution);
        Assert.Equal(600m, tuitionAcc.Balance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, tuitionAcc.Balance.Side);
        Assert.True(tuitionAcc.IsAbnormalBalance);
    }

    [Fact]
    public async Task GroupHierarchy_AvoidsDoubleCounting()
    {
        var voucher = CreateVoucher("V01", _inPeriodDate);
        PostJournal(voucher, je =>
        {
            je.AddDebitLine(_cashAccount, 1300m, "desc");
            je.AddCreditLine(_tuitionIncomeAccount, 1000m, "desc");
            je.AddCreditLine(_transportIncomeAccount, 300m, "desc");
        });

        var query = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate);
        var result = await _reader.GetProfitAndLossAsync(query, CancellationToken.None);

        Assert.Equal(1300m, result.TotalIncome);

        var rootGroup = result.Income.RootGroups.Single(g => g.GroupId == _incomeGroup.Id);
        Assert.Equal(1300m, rootGroup.GroupTotal);
        Assert.Equal(1000m, rootGroup.Accounts.Single().Contribution);

        var childGroup = rootGroup.SubGroups.Single();
        Assert.Equal(300m, childGroup.GroupTotal);

        var grandchildGroup = childGroup.SubGroups.Single();
        Assert.Equal(300m, grandchildGroup.GroupTotal);
        Assert.Equal(300m, grandchildGroup.Accounts.Single().Contribution);
    }

    [Fact]
    public async Task DateFiltering_OnlyIncludesInPeriod()
    {
        var voucherPre = CreateVoucher("V01", _prePeriodDate, period: _prePeriod);
        PostJournal(voucherPre, je =>
        {
            je.AddDebitLine(_cashAccount, 5000m, "desc");
            je.AddCreditLine(_tuitionIncomeAccount, 5000m, "desc");
        });

        var voucherIn = CreateVoucher("V02", _inPeriodDate, period: _period);
        PostJournal(voucherIn, je =>
        {
            je.AddDebitLine(_cashAccount, 2000m, "desc");
            je.AddCreditLine(_tuitionIncomeAccount, 2000m, "desc");
        });

        var query = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate);
        var result = await _reader.GetProfitAndLossAsync(query, CancellationToken.None);

        Assert.Equal(2000m, result.TotalIncome);
    }

    [Fact]
    public async Task Reversal_OriginalAndReversalInPeriod_IsNetZero_ButVisible()
    {
        var voucher = CreateVoucher("V01", _inPeriodDate);
        var je = PostJournal(voucher, je =>
        {
            je.AddDebitLine(_salaryExpenseAccount, 1000m, "desc");
            je.AddCreditLine(_cashAccount, 1000m, "desc");
        });
        
        _dbContext.ChangeTracker.Clear();
        var origVoucherReload = await _dbContext.Vouchers.FindAsync(voucher.Id);
        var origJournalReload = await _dbContext.JournalEntries.Include(j => j.Lines).SingleAsync(j => j.Id == je.Id);

        var reversalService = new AccountingReversalService();
        var accounts = new[] { _cashAccount, _tuitionIncomeAccount, _transportIncomeAccount, _salaryExpenseAccount, _electricityExpenseAccount };
        var (revV, revJ) = reversalService.Reverse(origVoucherReload!, origJournalReload!, _fy, _period, accounts, "V01-REV", _inPeriodDate, "user1", "Rev");

        _dbContext.Vouchers.Add(revV);
        _dbContext.JournalEntries.Add(revJ);
        await _dbContext.SaveChangesAsync();

        var query = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate, null, false);
        var result = await _reader.GetProfitAndLossAsync(query, CancellationToken.None);

        Assert.Equal(0m, result.TotalExpense);
        
        var acc = result.Expense.RootGroups.Single().Accounts.Single();
        Assert.Equal(1000m, acc.PeriodDebits);
        Assert.Equal(1000m, acc.PeriodCredits);
        Assert.Equal(0m, acc.Contribution);
        Assert.Equal(0m, acc.Balance.Amount);
    }

    [Fact]
    public async Task TrialBalanceConsistencyTest()
    {
        var v1 = CreateVoucher("V01", _inPeriodDate);
        PostJournal(v1, je =>
        {
            je.AddDebitLine(_cashAccount, 2500m, "desc");
            je.AddCreditLine(_tuitionIncomeAccount, 1000m, "desc");
            je.AddCreditLine(_transportIncomeAccount, 1500m, "desc");
        });
        
        var v2 = CreateVoucher("V02", _inPeriodDate);
        PostJournal(v2, je =>
        {
            je.AddDebitLine(_salaryExpenseAccount, 800m, "desc");
            je.AddCreditLine(_cashAccount, 800m, "desc");
        });

        var voucherPre = CreateVoucher("VPRE", _prePeriodDate, period: _prePeriod);
        PostJournal(voucherPre, je =>
        {
            je.AddDebitLine(_cashAccount, 5000m, "desc");
            je.AddCreditLine(_tuitionIncomeAccount, 5000m, "desc");
        });

        // Query Apr 1 to Mar 31 (excludes pre period)
        var plQuery = new GetProfitAndLossQuery(_org.Id, _fy.Id, _startDate, _endDate);
        var plResult = await _reader.GetProfitAndLossAsync(plQuery, CancellationToken.None);

        var tbQuery = new GetTrialBalanceQuery(_org.Id, _fy.Id, _startDate, _endDate, null, false);
        var tbResult = await _tbReader.ReadTrialBalanceAsync(tbQuery, CancellationToken.None);

        var tbDict = tbResult.ToDictionary(r => r.LedgerAccountId);

        var plAccounts = plResult.Income.RootGroups.SelectMany(g => GetAccountsRecursive(g))
            .Concat(plResult.Expense.RootGroups.SelectMany(g => GetAccountsRecursive(g)))
            .ToList();

        foreach (var plAcc in plAccounts)
        {
            var tbAcc = tbDict[plAcc.LedgerAccountId];
            Assert.Equal(plAcc.PeriodDebits, tbAcc.PeriodDebits);
            Assert.Equal(plAcc.PeriodCredits, tbAcc.PeriodCredits);
        }
    }

    private System.Collections.Generic.IEnumerable<ProfitAndLossAccountDto> GetAccountsRecursive(ProfitAndLossGroupDto group)
    {
        foreach (var acc in group.Accounts)
            yield return acc;
        foreach (var sub in group.SubGroups)
            foreach (var acc in GetAccountsRecursive(sub))
                yield return acc;
    }
}
