using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Queries.Accounting.Ledger;
using SchoolERP.Application.Queries.Accounting.BalanceSheet;
using SchoolERP.Application.Queries.Accounting;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using SchoolERP.Infrastructure.Persistence;
using SchoolERP.Infrastructure.Queries.Accounting;
using Xunit;

namespace SchoolERP.IntegrationTests.Queries.Accounting;

public class BalanceSheetTests : IAsyncLifetime
{
    private readonly string _databaseName;
    private readonly string _connectionString;
    private SchoolErpDbContext _dbContext = null!;
    private IBalanceSheetReader _reader = null!;
    private GetBalanceSheetQueryHandler _handler = null!;

    public BalanceSheetTests()
    {
        _databaseName = $"SchoolERP_BalanceSheetTest_{Guid.NewGuid()}";
        _connectionString = $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true";
    }

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<SchoolErpDbContext>()
            .UseSqlServer(_connectionString)
            .Options;

        _dbContext = new SchoolErpDbContext(options);
        await _dbContext.Database.EnsureDeletedAsync();
        await _dbContext.Database.EnsureCreatedAsync();

        _reader = new BalanceSheetReader(_dbContext);
        _handler = new GetBalanceSheetQueryHandler(_reader);
    }

    public async Task DisposeAsync()
    {
        if (_dbContext != null)
        {
            await _dbContext.Database.EnsureDeletedAsync();
            await _dbContext.DisposeAsync();
        }
    }

    private async Task<(Organization Org, FinancialYear Fy, AccountingPeriod Period, LedgerAccount Cash, LedgerAccount Fee, LedgerAccount Capital, LedgerAccount Rent, LedgerAccount Loan, Branch Branch)> SetupBasicInfrastructureAsync()
    {
        var org = new Organization("Balance Sheet Test Org");
        var branch = new Branch(org.Id, "Main Branch", "MB01");
        var fy = org.AddFinancialYear("2023", new DateOnly(2023, 4, 1), new DateOnly(2024, 3, 31));
        var period = fy.AddPeriod("Year", new DateOnly(2023, 4, 1), new DateOnly(2024, 3, 31));

        var assetGroup = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var cashAcc = org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);

        var liabilityGroup = org.AddRootAccountGroup("2000", "Liabilities", null, AccountType.Liability);
        var loanAcc = org.AddLedgerAccount(liabilityGroup, "2001", "Bank Loan", null, false, true);
        
        var equityGroup = org.AddRootAccountGroup("3000", "Equity", null, AccountType.Equity);
        var capitalAcc = org.AddLedgerAccount(equityGroup, "3001", "Capital", null, false, true);

        var revGroup = org.AddRootAccountGroup("4000", "Revenue", null, AccountType.Income);
        var feeAcc = org.AddLedgerAccount(revGroup, "4001", "Sales", null, false, true);

        var expGroup = org.AddRootAccountGroup("5000", "Expenses", null, AccountType.Expense);
        var rentAcc = org.AddLedgerAccount(expGroup, "5001", "Rent", null, false, true);

        _dbContext.Organizations.Add(org);
        _dbContext.Branches.Add(branch);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        return (org, fy, period, cashAcc, feeAcc, capitalAcc, rentAcc, loanAcc, branch);
    }

    private async Task<(Voucher Voucher, JournalEntry Journal)> CreateAndPostJournalAsync(
        Organization org, FinancialYear fy, AccountingPeriod period, string vNo, DateOnly vDate, 
        LedgerAccount debitAcc, LedgerAccount creditAcc, decimal amount, Branch? branch = null)
    {
        var voucher = new Voucher(org, fy, period, vNo, VoucherType.Journal, vDate, "Test", "user1", branch);
        voucher.Submit("user1");
        voucher.Approve("user2");

        var journal = JournalEntry.CreateFromVoucher(voucher, "Test Journal");
        journal.AddDebitLine(debitAcc, amount, "Debit");
        journal.AddCreditLine(creditAcc, amount, "Credit");
        journal.Finalize(fy, period);

        var postingService = new SchoolERP.Domain.Accounting.AccountingPostingService();
        postingService.Post(voucher, journal, fy, period, new[] { debitAcc, creditAcc }, "user3");

        _dbContext.Vouchers.Add(voucher);
        _dbContext.JournalEntries.Add(journal);
        await _dbContext.SaveChangesAsync();
        
        return (voucher, journal);
    }

    [Fact]
    public async Task Should_Return_Balanced_Sheet_And_Satisfy_Accounting_Equation()
    {
        // Arrange
        var setup = await SetupBasicInfrastructureAsync();

        // 1. Initial Investment (Cash +1000, Capital +1000) on 2023-04-01
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2023, 4, 1), setup.Cash, setup.Capital, 1000m, setup.Branch);

        // 2. Sales (Cash +500, Sales +500) on 2023-05-01
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V02", new DateOnly(2023, 5, 1), setup.Cash, setup.Fee, 500m, setup.Branch);

        // 3. Rent Expense (Rent +200, Cash -200) on 2023-06-01
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V03", new DateOnly(2023, 6, 1), setup.Rent, setup.Cash, 200m, setup.Branch);

        // 4. Loan (Cash +1500, Loan +1500) on 2023-07-01
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V04", new DateOnly(2023, 7, 1), setup.Cash, setup.Loan, 1500m, setup.Branch);

        _dbContext.ChangeTracker.Clear();

        // Act
        var query = new GetBalanceSheetQuery(setup.Org.Id, setup.Fy.Id, new DateOnly(2023, 12, 31));
        var result = await _handler.Handle(query, default);

        // Assert
        Assert.NotNull(result);
        Assert.True(result.IsBalanced);
        Assert.True(result.AccountingEquationSatisfied);
        Assert.Equal(0m, result.Difference);

        // Asset Total: Cash = 1000 + 500 - 200 + 1500 = 2800
        Assert.Equal(2800m, result.TotalAssets);
        Assert.Equal(2800m, result.Assets.SectionTotal);
        var cashAccount = result.Assets.RootGroups.SelectMany(g => g.Accounts).FirstOrDefault(a => a.AccountId == setup.Cash.Id);
        Assert.NotNull(cashAccount);
        Assert.Equal(2800m, cashAccount.Balance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, cashAccount.Balance.Side);
        Assert.Equal(2800m, cashAccount.Contribution);

        // Liability Total: Loan = 1500
        Assert.Equal(2800m, result.TotalLiabilitiesAndEquity);
        Assert.Equal(1500m, result.Liabilities.SectionTotal);

        // Equity Total: Capital (1000) + Current Year Profit (Sales 500 - Rent 200 = 300) = 1300
        Assert.Equal(1300m, result.Equity.SectionTotal);
        var capitalAccount = result.Equity.RootGroups.SelectMany(g => g.Accounts).FirstOrDefault(a => a.AccountId == setup.Capital.Id);
        Assert.NotNull(capitalAccount);
        Assert.Equal(1000m, capitalAccount.Balance.Amount);
        
        // Find Current Year Profit (Synthetic Account)
        var cypAccount = result.Equity.RootGroups.SelectMany(g => g.Accounts).FirstOrDefault(a => a.AccountCode == "CYP");
        Assert.NotNull(cypAccount);
        Assert.Equal(300m, cypAccount.Balance.Amount); // 500 - 200
        Assert.Equal(AccountingBalanceSide.Credit, cypAccount.Balance.Side); // Profit is Credit
        Assert.Equal(300m, cypAccount.Contribution);
    }
}
