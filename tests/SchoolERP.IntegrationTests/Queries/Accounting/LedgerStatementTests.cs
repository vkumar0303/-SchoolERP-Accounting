using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Queries.Accounting.Ledger;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using SchoolERP.Infrastructure.Persistence;
using SchoolERP.Infrastructure.Queries.Accounting;
using Xunit;

namespace SchoolERP.IntegrationTests.Queries.Accounting;

public class LedgerStatementTests : IAsyncLifetime
{
    private readonly string _databaseName;
    private readonly string _connectionString;
    private SchoolErpDbContext _dbContext = null!;
    private LedgerStatementReader _reader = null!;
    private GetLedgerStatementQueryHandler _handler = null!;

    public LedgerStatementTests()
    {
        _databaseName = $"SchoolERP_LedgerTest_{Guid.NewGuid()}";
        _connectionString = $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true";
    }

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<SchoolErpDbContext>()
            .UseSqlServer(_connectionString)
            .Options;

        _dbContext = new SchoolErpDbContext(options);
        await _dbContext.Database.MigrateAsync();
        
        _reader = new LedgerStatementReader(_dbContext);
        _handler = new GetLedgerStatementQueryHandler(_reader);
    }

    public async Task DisposeAsync()
    {
        if (_dbContext != null)
        {
            await _dbContext.Database.EnsureDeletedAsync();
            await _dbContext.DisposeAsync();
        }
    }

    private async Task<(Organization Org, FinancialYear Fy, AccountingPeriod Period, LedgerAccount Cash, LedgerAccount Fee, Branch Branch)> SetupBasicInfrastructureAsync()
    {
        var org = new Organization("Ledger Test Org");
        var branch = new Branch(org.Id, "Main Branch", "MB01");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        var period = fy.AddPeriod("Apr", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));
        var mayPeriod = fy.AddPeriod("May", new DateOnly(2026, 5, 1), new DateOnly(2026, 5, 31));

        var assetGroup = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var cashAcc = org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);
        var revGroup = org.AddRootAccountGroup("4000", "Revenue", null, AccountType.Income);
        var feeAcc = org.AddLedgerAccount(revGroup, "4001", "Fees", null, false, true);

        _dbContext.Organizations.Add(org);
        _dbContext.Branches.Add(branch);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        return (org, fy, period, cashAcc, feeAcc, branch);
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

        var postingService = new AccountingPostingService();
        postingService.Post(voucher, journal, fy, period, new[] { debitAcc, creditAcc }, "user3");

        _dbContext.Vouchers.Add(voucher);
        _dbContext.JournalEntries.Add(journal);
        await _dbContext.SaveChangesAsync();
        
        return (voucher, journal);
    }

    private async Task<(Voucher Voucher, JournalEntry Journal)> CreateAndPostCompoundJournalAsync(
        Organization org, FinancialYear fy, AccountingPeriod period, string vNo, DateOnly vDate, 
        LedgerAccount debitAcc, LedgerAccount creditAcc1, decimal amount1, LedgerAccount creditAcc2, decimal amount2)
    {
        var voucher = new Voucher(org, fy, period, vNo, VoucherType.Journal, vDate, "Test Compound", "user1");
        voucher.Submit("user1");
        voucher.Approve("user2");

        var journal = JournalEntry.CreateFromVoucher(voucher, "Compound Journal");
        journal.AddDebitLine(debitAcc, amount1 + amount2, "Debit total");
        journal.AddCreditLine(creditAcc1, amount1, "Credit 1");
        journal.AddCreditLine(creditAcc2, amount2, "Credit 2");
        journal.Finalize(fy, period);

        var postingService = new AccountingPostingService();
        postingService.Post(voucher, journal, fy, period, new[] { debitAcc, creditAcc1, creditAcc2 }, "user3");

        _dbContext.Vouchers.Add(voucher);
        _dbContext.JournalEntries.Add(journal);
        await _dbContext.SaveChangesAsync();
        
        return (voucher, journal);
    }

    [Fact]
    public async Task EmptyLedger_ReturnsZeroBalances()
    {
        var setup = await SetupBasicInfrastructureAsync();

        var query = new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30)
        };

        var result = await _handler.HandleAsync(query);

        Assert.Equal(0m, result.OpeningBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Zero, result.OpeningBalance.Side);
        Assert.Equal(0m, result.TotalDebits);
        Assert.Equal(0m, result.TotalCredits);
        Assert.Equal(0m, result.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Zero, result.ClosingBalance.Side);
        Assert.Empty(result.Transactions);
        
        AssertReconciliationInvariant(result);
    }

    [Fact]
    public async Task BasicDebitLedger_ReturnsCorrectBalances()
    {
        var setup = await SetupBasicInfrastructureAsync();
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 1000m);
        _dbContext.ChangeTracker.Clear();

        var query = new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30)
        };

        var result = await _handler.HandleAsync(query);

        Assert.Equal(0m, result.OpeningBalance.Amount);
        Assert.Equal(1000m, result.TotalDebits);
        Assert.Equal(0m, result.TotalCredits);
        Assert.Equal(1000m, result.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, result.ClosingBalance.Side);
        Assert.Single(result.Transactions);
        
        AssertReconciliationInvariant(result);
    }

    [Fact]
    public async Task BasicCreditLedger_ReturnsCorrectBalances()
    {
        var setup = await SetupBasicInfrastructureAsync();
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 1000m);
        _dbContext.ChangeTracker.Clear();

        var query = new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Fee.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30)
        };

        var result = await _handler.HandleAsync(query);

        Assert.Equal(0m, result.OpeningBalance.Amount);
        Assert.Equal(0m, result.TotalDebits);
        Assert.Equal(1000m, result.TotalCredits);
        Assert.Equal(1000m, result.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Credit, result.ClosingBalance.Side); // Income account
        Assert.Single(result.Transactions);
        
        AssertReconciliationInvariant(result);
    }

    [Fact]
    public async Task OpeningBalance_IncludedCorrectly()
    {
        var setup = await SetupBasicInfrastructureAsync();
        // Apr 5
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 1000m);
        // Apr 10
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V02", new DateOnly(2026, 4, 10), setup.Cash, setup.Fee, 500m);
        _dbContext.ChangeTracker.Clear();

        // Query Apr 10 to Apr 30
        var query = new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 10),
            ToDate = new DateOnly(2026, 4, 30)
        };

        var result = await _handler.HandleAsync(query);

        Assert.Equal(1000m, result.OpeningBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, result.OpeningBalance.Side);
        Assert.Equal(500m, result.TotalDebits);
        Assert.Equal(0m, result.TotalCredits);
        Assert.Equal(1500m, result.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, result.ClosingBalance.Side);
        Assert.Single(result.Transactions); // Only V02 is in movement
        
        AssertReconciliationInvariant(result);
    }

    [Fact]
    public async Task RunningBalance_CalculatedCorrectly()
    {
        var setup = await SetupBasicInfrastructureAsync();
        // Cash: Dr 5000, Cr 1200, Cr 800
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 1), setup.Cash, setup.Fee, 5000m);
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V02", new DateOnly(2026, 4, 2), setup.Fee, setup.Cash, 1200m);
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V03", new DateOnly(2026, 4, 3), setup.Fee, setup.Cash, 800m);
        _dbContext.ChangeTracker.Clear();

        var query = new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30)
        };

        var result = await _handler.HandleAsync(query);

        Assert.Equal(3, result.Transactions.Count);
        
        Assert.Equal(5000m, result.Transactions[0].Balance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, result.Transactions[0].Balance.Side);

        Assert.Equal(3800m, result.Transactions[1].Balance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, result.Transactions[1].Balance.Side);

        Assert.Equal(3000m, result.Transactions[2].Balance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, result.Transactions[2].Balance.Side);

        Assert.Equal(3000m, result.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, result.ClosingBalance.Side);

        AssertReconciliationInvariant(result);
    }

    [Fact]
    public async Task DraftAndFinalized_ExcludedFromLedger()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Finalized but NOT Posted
        var v1 = new Voucher(setup.Org, setup.Fy, setup.Period, "NOT-POSTED-1", VoucherType.Journal, new DateOnly(2026, 4, 2), "Test", "user1");
        v1.Submit("user1");
        v1.Approve("user2");
        _dbContext.Vouchers.Add(v1);

        var j1 = JournalEntry.CreateFromVoucher(v1, "Draft");
        j1.AddDebitLine(setup.Cash, 100m, "D");
        j1.AddCreditLine(setup.Fee, 100m, "C");
        j1.Finalize(setup.Fy, setup.Period);
        _dbContext.JournalEntries.Add(j1);

        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var query = new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30)
        };

        var result = await _handler.HandleAsync(query);

        Assert.Empty(result.Transactions);
        Assert.Equal(0m, result.ClosingBalance.Amount);
    }

    [Fact]
    public async Task Reversal_IncludesBothAndNetsToZero()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Original: Dr Cash 1000, Cr Fee 1000
        var (origVoucher, origJournal) = await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 1000m);
        
        _dbContext.ChangeTracker.Clear();
        var origVoucherReload = await _dbContext.Vouchers.FindAsync(origVoucher.Id);
        var origJournalReload = await _dbContext.JournalEntries.Include(j => j.Lines).SingleAsync(j => j.Id == origJournal.Id);

        var reversalService = new AccountingReversalService();
        var (revV, revJ) = reversalService.Reverse(origVoucherReload!, origJournalReload!, setup.Fy, setup.Period, new[] { setup.Cash, setup.Fee }, "V01-REV", new DateOnly(2026, 4, 6), "user1", "Error");

        _dbContext.Vouchers.Add(revV);
        _dbContext.JournalEntries.Add(revJ);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var query = new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30)
        };

        var result = await _handler.HandleAsync(query);

        Assert.Equal(2, result.Transactions.Count);
        Assert.Equal(0m, result.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Zero, result.ClosingBalance.Side);
        
        Assert.Equal(1000m, result.TotalDebits); // From original
        Assert.Equal(1000m, result.TotalCredits); // From reversal
        
        Assert.False(result.Transactions[0].IsReversal);
        Assert.True(result.Transactions[1].IsReversal);
        
        AssertReconciliationInvariant(result);
    }

    [Fact]
    public async Task CompoundJournal_AvoidsRowMultiplication()
    {
        var org = new Organization("Compound Test Org");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        var period = fy.AddPeriod("Apr", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));
        
        var assetGroup = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var cashAcc = org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);
        
        var revGroup1 = org.AddRootAccountGroup("4000", "Revenue", null, AccountType.Income);
        var feeAcc = org.AddLedgerAccount(revGroup1, "4001", "Fees", null, false, true);
        
        var revGroup2 = org.AddRootAccountGroup("4002", "Other Revenue", null, AccountType.Income);
        var otherFeeAcc = org.AddLedgerAccount(revGroup2, "4003", "Other Fees", null, false, true);

        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();
        
        // Dr Cash 1000, Cr Fee 700, Cr OtherFee 300
        await CreateAndPostCompoundJournalAsync(org, fy, period, "V01", new DateOnly(2026, 4, 5), cashAcc, feeAcc, 700m, otherFeeAcc, 300m);
        _dbContext.ChangeTracker.Clear();

        var query = new GetLedgerStatementQuery
        {
            OrganizationId = org.Id,
            FinancialYearId = fy.Id,
            LedgerAccountId = cashAcc.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30)
        };

        var result = await _handler.HandleAsync(query);

        Assert.Single(result.Transactions);
        Assert.Equal(1000m, result.Transactions[0].DebitAmount);
        Assert.Equal(0m, result.Transactions[0].CreditAmount);
        Assert.Equal(1000m, result.ClosingBalance.Amount);
        
        AssertReconciliationInvariant(result);
    }

    [Fact]
    public async Task BranchFiltering_IsolatesBranchActivity()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Create a second branch
        var branch2 = new Branch(setup.Org.Id, "Branch 2", "B2");
        _dbContext.Branches.Add(branch2);
        await _dbContext.SaveChangesAsync();
        
        // Transaction on Branch 1 (setup.Branch) - 1000 Dr
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 1000m, setup.Branch);
        
        // Transaction on Branch 2 - 500 Dr
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V02", new DateOnly(2026, 4, 6), setup.Cash, setup.Fee, 500m, branch2);
        
        // Transaction with NULL branch - 200 Dr
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V03", new DateOnly(2026, 4, 7), setup.Cash, setup.Fee, 200m, null);
        
        _dbContext.ChangeTracker.Clear();

        // 1. Query Branch 1
        var queryB1 = new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30),
            BranchId = setup.Branch.Id
        };

        var resultB1 = await _handler.HandleAsync(queryB1);
        Assert.Single(resultB1.Transactions);
        Assert.Equal(1000m, resultB1.ClosingBalance.Amount);
        
        // 2. Query Branch 2
        var queryB2 = queryB1 with { BranchId = branch2.Id };
        var resultB2 = await _handler.HandleAsync(queryB2);
        Assert.Single(resultB2.Transactions);
        Assert.Equal(500m, resultB2.ClosingBalance.Amount);
        
        // 3. Query Org-wide (No branch filter)
        var queryOrg = queryB1 with { BranchId = null };
        var resultOrg = await _handler.HandleAsync(queryOrg);
        Assert.Equal(3, resultOrg.Transactions.Count);
        Assert.Equal(1700m, resultOrg.ClosingBalance.Amount);
        
        AssertReconciliationInvariant(resultB1);
        AssertReconciliationInvariant(resultB2);
        AssertReconciliationInvariant(resultOrg);
    }

    [Fact]
    public async Task SameDateOrdering_IsDeterministic()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Post 3 transactions on same date
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V03", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 300m);
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 100m);
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V02", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 200m);
        
        _dbContext.ChangeTracker.Clear();

        var query = new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30)
        };

        var result = await _handler.HandleAsync(query);

        Assert.Equal(3, result.Transactions.Count);
        // Should sort by date, then voucher number
        Assert.Equal("V01", result.Transactions[0].VoucherNumber);
        Assert.Equal("V02", result.Transactions[1].VoucherNumber);
        Assert.Equal("V03", result.Transactions[2].VoucherNumber);
    }

    [Fact]
    public async Task Validation_ThrowsOnInvalidInput()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // 1. Invalid Date Range
        await Assert.ThrowsAsync<ArgumentException>(() => _handler.HandleAsync(new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id,
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 30),
            ToDate = new DateOnly(2026, 4, 1) // ToDate < FromDate
        }));

        // 2. Ledger belongs to another org
        var org2 = new Organization("Org 2");
        _dbContext.Organizations.Add(org2);
        await _dbContext.SaveChangesAsync();

        await Assert.ThrowsAsync<DomainException>(() => _handler.HandleAsync(new GetLedgerStatementQuery
        {
            OrganizationId = org2.Id, // Mismatch
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2026, 4, 1),
            ToDate = new DateOnly(2026, 4, 30)
        }));

        // 3. Out of FY Bounds
        await Assert.ThrowsAsync<DomainException>(() => _handler.HandleAsync(new GetLedgerStatementQuery
        {
            OrganizationId = setup.Org.Id, 
            FinancialYearId = setup.Fy.Id,
            LedgerAccountId = setup.Cash.Id,
            FromDate = new DateOnly(2025, 4, 1), // Outside FY
            ToDate = new DateOnly(2026, 4, 30)
        }));
    }

    private void AssertReconciliationInvariant(LedgerStatementDto statement)
    {
        decimal openingSigned = statement.OpeningBalance.Side == AccountingBalanceSide.Debit 
            ? statement.OpeningBalance.Amount 
            : (statement.OpeningBalance.Side == AccountingBalanceSide.Credit ? -statement.OpeningBalance.Amount : 0);
            
        decimal expectedClosingSigned = openingSigned + statement.TotalDebits - statement.TotalCredits;
        
        decimal actualClosingSigned = statement.ClosingBalance.Side == AccountingBalanceSide.Debit 
            ? statement.ClosingBalance.Amount 
            : (statement.ClosingBalance.Side == AccountingBalanceSide.Credit ? -statement.ClosingBalance.Amount : 0);

        Assert.Equal(expectedClosingSigned, actualClosingSigned);

        if (statement.Transactions.Any())
        {
            var lastTxn = statement.Transactions.Last();
            Assert.Equal(statement.ClosingBalance.Amount, lastTxn.Balance.Amount);
            Assert.Equal(statement.ClosingBalance.Side, lastTxn.Balance.Side);
        }
    }
}
