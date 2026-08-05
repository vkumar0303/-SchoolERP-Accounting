using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Queries.Accounting.Ledger;
using SchoolERP.Application.Queries.Accounting.TrialBalance;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using SchoolERP.Infrastructure.Persistence;
using SchoolERP.Infrastructure.Queries.Accounting;
using Xunit;

namespace SchoolERP.IntegrationTests.Queries.Accounting;

public class TrialBalanceTests : IAsyncLifetime
{
    private readonly string _databaseName;
    private readonly string _connectionString;
    private SchoolErpDbContext _dbContext = null!;
    private TrialBalanceReader _reader = null!;
    private GetTrialBalanceQueryHandler _handler = null!;

    public TrialBalanceTests()
    {
        _databaseName = $"SchoolERP_TrialBalanceTest_{Guid.NewGuid()}";
        _connectionString = $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true";
    }

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<SchoolErpDbContext>()
            .UseSqlServer(_connectionString)
            .Options;

        _dbContext = new SchoolErpDbContext(options);
        await _dbContext.Database.MigrateAsync();
        
        _reader = new TrialBalanceReader(_dbContext);
        _handler = new GetTrialBalanceQueryHandler(_reader);
    }

    public async Task DisposeAsync()
    {
        if (_dbContext != null)
        {
            await _dbContext.Database.EnsureDeletedAsync();
            await _dbContext.DisposeAsync();
        }
    }

    private async Task<(Organization Org, FinancialYear Fy, AccountingPeriod Period, LedgerAccount Cash, LedgerAccount Fee, LedgerAccount Bank, LedgerAccount Salary, LedgerAccount Electricity, Branch Branch, AccountingPeriod MayPeriod)> SetupBasicInfrastructureAsync()
    {
        var org = new Organization("Trial Balance Test Org");
        var branch = new Branch(org.Id, "Main Branch", "MB01");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        var period = fy.AddPeriod("Apr", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));
        var mayPeriod = fy.AddPeriod("May", new DateOnly(2026, 5, 1), new DateOnly(2026, 5, 31));

        var assetGroup = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var cashAcc = org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);
        var bankAcc = org.AddLedgerAccount(assetGroup, "1002", "Bank", null, false, true);
        
        var revGroup = org.AddRootAccountGroup("4000", "Revenue", null, AccountType.Income);
        var feeAcc = org.AddLedgerAccount(revGroup, "4001", "Fees", null, false, true);

        var expGroup = org.AddRootAccountGroup("5000", "Expenses", null, AccountType.Expense);
        var salaryAcc = org.AddLedgerAccount(expGroup, "5001", "Salary", null, false, true);
        var elecAcc = org.AddLedgerAccount(expGroup, "5002", "Electricity", null, false, true);

        _dbContext.Organizations.Add(org);
        _dbContext.Branches.Add(branch);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        return (org, fy, period, cashAcc, feeAcc, bankAcc, salaryAcc, elecAcc, branch, mayPeriod);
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

    [Fact]
    public async Task EmptyTrialBalance_ReturnsBalancedZeroes()
    {
        var setup = await SetupBasicInfrastructureAsync();

        var query = new GetTrialBalanceQuery(
            setup.Org.Id,
            setup.Fy.Id,
            new DateOnly(2026, 4, 1),
            new DateOnly(2026, 4, 30),
            IncludeZeroBalanceAccounts: false
        );

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Empty(result.Rows);
        Assert.Equal(0, result.TotalOpeningDebits);
        Assert.Equal(0, result.TotalOpeningCredits);
        Assert.Equal(0, result.TotalPeriodDebits);
        Assert.Equal(0, result.TotalPeriodCredits);
        Assert.Equal(0, result.TotalClosingDebits);
        Assert.Equal(0, result.TotalClosingCredits);
        Assert.True(result.IsBalanced);
    }

    [Fact]
    public async Task IncludeZeroBalanceAccounts_ReturnsAllActiveAndInactive()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Deactivate Cash account
        var cashReload = await _dbContext.LedgerAccounts.FindAsync(setup.Cash.Id);
        cashReload!.Deactivate();
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var query = new GetTrialBalanceQuery(
            setup.Org.Id,
            setup.Fy.Id,
            new DateOnly(2026, 4, 1),
            new DateOnly(2026, 4, 30),
            IncludeZeroBalanceAccounts: true
        );

        var result = await _handler.Handle(query, CancellationToken.None);

        // Should return 5 accounts (Cash, Fee, Bank, Salary, Electricity)
        Assert.Equal(5, result.Rows.Count);
        Assert.Contains(result.Rows, r => r.LedgerAccountId == setup.Cash.Id);
        Assert.Contains(result.Rows, r => r.LedgerAccountId == setup.Fee.Id);
    }

    [Fact]
    public async Task BasicBalancedTransaction_ReconcilesPerfectly()
    {
        var setup = await SetupBasicInfrastructureAsync();
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 1000m);
        _dbContext.ChangeTracker.Clear();

        var query = new GetTrialBalanceQuery(
            setup.Org.Id,
            setup.Fy.Id,
            new DateOnly(2026, 4, 1),
            new DateOnly(2026, 4, 30)
        );

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(2, result.Rows.Count);
        
        var cashRow = result.Rows.Single(r => r.LedgerAccountId == setup.Cash.Id);
        var feeRow = result.Rows.Single(r => r.LedgerAccountId == setup.Fee.Id);

        Assert.Equal(1000m, cashRow.TotalDebits);
        Assert.Equal(0m, cashRow.TotalCredits);
        Assert.Equal(AccountingBalanceSide.Debit, cashRow.ClosingBalance.Side);
        Assert.Equal(1000m, cashRow.ClosingBalance.Amount);

        Assert.Equal(0m, feeRow.TotalDebits);
        Assert.Equal(1000m, feeRow.TotalCredits);
        Assert.Equal(AccountingBalanceSide.Credit, feeRow.ClosingBalance.Side);
        Assert.Equal(1000m, feeRow.ClosingBalance.Amount);

        Assert.Equal(1000m, result.TotalPeriodDebits);
        Assert.Equal(1000m, result.TotalPeriodCredits);
        Assert.Equal(1000m, result.TotalClosingDebits);
        Assert.Equal(1000m, result.TotalClosingCredits);
        Assert.True(result.IsBalanced);
    }

    [Fact]
    public async Task OpeningBalance_PeriodMovement_ClosingBalance_CalculatedCorrectly()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Before FromDate (Apr 5) - Opening balance
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 10000m);
        
        // Inside Period (Apr 15) - Movement
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V02", new DateOnly(2026, 4, 15), setup.Cash, setup.Fee, 5000m);
        
        _dbContext.ChangeTracker.Clear();

        var query = new GetTrialBalanceQuery(
            setup.Org.Id,
            setup.Fy.Id,
            new DateOnly(2026, 4, 10), // Note: starts at Apr 10
            new DateOnly(2026, 4, 30)
        );

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(2, result.Rows.Count);
        
        var cashRow = result.Rows.Single(r => r.LedgerAccountId == setup.Cash.Id);
        Assert.Equal(AccountingBalanceSide.Debit, cashRow.OpeningBalance.Side);
        Assert.Equal(10000m, cashRow.OpeningBalance.Amount);
        Assert.Equal(5000m, cashRow.TotalDebits);
        Assert.Equal(0m, cashRow.TotalCredits);
        Assert.Equal(AccountingBalanceSide.Debit, cashRow.ClosingBalance.Side);
        Assert.Equal(15000m, cashRow.ClosingBalance.Amount);

        var feeRow = result.Rows.Single(r => r.LedgerAccountId == setup.Fee.Id);
        Assert.Equal(AccountingBalanceSide.Credit, feeRow.OpeningBalance.Side);
        Assert.Equal(10000m, feeRow.OpeningBalance.Amount);
        Assert.Equal(0m, feeRow.TotalDebits);
        Assert.Equal(5000m, feeRow.TotalCredits);
        Assert.Equal(AccountingBalanceSide.Credit, feeRow.ClosingBalance.Side);
        Assert.Equal(15000m, feeRow.ClosingBalance.Amount);

        Assert.True(result.IsBalanced);
        Assert.Equal(10000m, result.TotalOpeningDebits);
        Assert.Equal(10000m, result.TotalOpeningCredits);
    }

    [Fact]
    public async Task AbnormalBalance_ResolvesToCorrectSide()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Fee is Income, so NormalBalance is Credit.
        // If we debit Fee by 1000 and credit Cash by 1000, Fee will have a Debit balance of 1000.
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Fee, setup.Cash, 1000m);
        _dbContext.ChangeTracker.Clear();

        var query = new GetTrialBalanceQuery(
            setup.Org.Id, setup.Fy.Id, new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));

        var result = await _handler.Handle(query, CancellationToken.None);
        
        var feeRow = result.Rows.Single(r => r.LedgerAccountId == setup.Fee.Id);
        Assert.Equal(AccountingBalanceSide.Debit, feeRow.ClosingBalance.Side); // Abnormal balance!
        Assert.Equal(1000m, feeRow.ClosingBalance.Amount);
    }

    [Fact]
    public async Task DraftAndFinalized_AreExcluded()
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
        j1.Finalize(setup.Fy, setup.Period); // Finalized
        _dbContext.JournalEntries.Add(j1);
        
        // Draft (Not finalized)
        var v2 = new Voucher(setup.Org, setup.Fy, setup.Period, "DRAFT-1", VoucherType.Journal, new DateOnly(2026, 4, 3), "Test", "user1");
        v2.Submit("user1");
        v2.Approve("user2");
        _dbContext.Vouchers.Add(v2);

        var j2 = JournalEntry.CreateFromVoucher(v2, "Draft 2");
        j2.AddDebitLine(setup.Bank, 100m, "D");
        j2.AddCreditLine(setup.Fee, 100m, "C");
        // DELIBERATELY NOT FINALIZED
        _dbContext.JournalEntries.Add(j2);

        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var query = new GetTrialBalanceQuery(
            setup.Org.Id, setup.Fy.Id, new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Empty(result.Rows); // Nothing should be included
    }

    [Fact]
    public async Task Reversal_InsideRange_NetsToZero()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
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

        var query = new GetTrialBalanceQuery(
            setup.Org.Id, setup.Fy.Id, new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));

        var result = await _handler.Handle(query, CancellationToken.None);

        var cashRow = result.Rows.Single(r => r.LedgerAccountId == setup.Cash.Id);
        Assert.Equal(1000m, cashRow.TotalDebits); // Orig
        Assert.Equal(1000m, cashRow.TotalCredits); // Rev
        Assert.Equal(AccountingBalanceSide.Zero, cashRow.ClosingBalance.Side);
        Assert.Equal(0m, cashRow.ClosingBalance.Amount);
    }

    [Fact]
    public async Task Reversal_FutureReversal_IsIgnored()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        var (origVoucher, origJournal) = await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 1000m);
        
        _dbContext.ChangeTracker.Clear();
        var origVoucherReload = await _dbContext.Vouchers.FindAsync(origVoucher.Id);
        var origJournalReload = await _dbContext.JournalEntries.Include(j => j.Lines).SingleAsync(j => j.Id == origJournal.Id);

        var reversalService = new AccountingReversalService();
        // Reversal is on May 5, outside query range (Apr 1 - Apr 30)
        var (revV, revJ) = reversalService.Reverse(origVoucherReload!, origJournalReload!, setup.Fy, setup.MayPeriod, new[] { setup.Cash, setup.Fee }, "V01-REV", new DateOnly(2026, 5, 5), "user1", "Error");

        _dbContext.Vouchers.Add(revV);
        _dbContext.JournalEntries.Add(revJ);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var query = new GetTrialBalanceQuery(
            setup.Org.Id, setup.Fy.Id, new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));

        var result = await _handler.Handle(query, CancellationToken.None);

        var cashRow = result.Rows.Single(r => r.LedgerAccountId == setup.Cash.Id);
        Assert.Equal(1000m, cashRow.TotalDebits);
        Assert.Equal(0m, cashRow.TotalCredits); // Reversal ignored
        Assert.Equal(1000m, cashRow.ClosingBalance.Amount);
    }

    [Fact]
    public async Task Reversal_OriginalBeforeRange_ReversalInsideRange()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Orig on Apr 5
        var (origVoucher, origJournal) = await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 1000m);
        
        _dbContext.ChangeTracker.Clear();
        var origVoucherReload = await _dbContext.Vouchers.FindAsync(origVoucher.Id);
        var origJournalReload = await _dbContext.JournalEntries.Include(j => j.Lines).SingleAsync(j => j.Id == origJournal.Id);

        var reversalService = new AccountingReversalService();
        // Reversal on Apr 15
        var (revV, revJ) = reversalService.Reverse(origVoucherReload!, origJournalReload!, setup.Fy, setup.Period, new[] { setup.Cash, setup.Fee }, "V01-REV", new DateOnly(2026, 4, 15), "user1", "Error");

        _dbContext.Vouchers.Add(revV);
        _dbContext.JournalEntries.Add(revJ);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        // Query Apr 10 - Apr 30
        var query = new GetTrialBalanceQuery(
            setup.Org.Id, setup.Fy.Id, new DateOnly(2026, 4, 10), new DateOnly(2026, 4, 30));

        var result = await _handler.Handle(query, CancellationToken.None);

        var cashRow = result.Rows.Single(r => r.LedgerAccountId == setup.Cash.Id);
        Assert.Equal(1000m, cashRow.OpeningBalance.Amount); // Orig is in opening
        Assert.Equal(0m, cashRow.TotalDebits);
        Assert.Equal(1000m, cashRow.TotalCredits); // Reversal is in period
        Assert.Equal(0m, cashRow.ClosingBalance.Amount);
    }

    [Fact]
    public async Task Reversal_BothBeforeRange()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Orig on Apr 5, Rev on Apr 6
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

        // Query Apr 10 - Apr 30
        var query = new GetTrialBalanceQuery(
            setup.Org.Id, setup.Fy.Id, new DateOnly(2026, 4, 10), new DateOnly(2026, 4, 30));

        var result = await _handler.Handle(query, CancellationToken.None);

        // Neither account should appear if they net to zero before the period
        Assert.Empty(result.Rows); 
    }

    [Fact]
    public async Task CompoundJournal_AvoidsRowMultiplication()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        var voucher = new Voucher(setup.Org, setup.Fy, setup.Period, "V01", VoucherType.Journal, new DateOnly(2026, 4, 5), "Test Compound", "user1");
        voucher.Submit("user1");
        voucher.Approve("user2");

        var journal = JournalEntry.CreateFromVoucher(voucher, "Compound Journal");
        journal.AddDebitLine(setup.Cash, 1000m, "Debit total");
        journal.AddCreditLine(setup.Fee, 700m, "Credit 1");
        journal.AddCreditLine(setup.Bank, 300m, "Credit 2");
        journal.Finalize(setup.Fy, setup.Period);

        var postingService = new AccountingPostingService();
        postingService.Post(voucher, journal, setup.Fy, setup.Period, new[] { setup.Cash, setup.Fee, setup.Bank }, "user3");

        _dbContext.Vouchers.Add(voucher);
        _dbContext.JournalEntries.Add(journal);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var query = new GetTrialBalanceQuery(
            setup.Org.Id, setup.Fy.Id, new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(3, result.Rows.Count);
        
        var cashRow = result.Rows.Single(r => r.LedgerAccountId == setup.Cash.Id);
        Assert.Equal(1000m, cashRow.TotalDebits); // Should not multiply to 2000!

        var feeRow = result.Rows.Single(r => r.LedgerAccountId == setup.Fee.Id);
        Assert.Equal(700m, feeRow.TotalCredits);

        var bankRow = result.Rows.Single(r => r.LedgerAccountId == setup.Bank.Id);
        Assert.Equal(300m, bankRow.TotalCredits);
    }

    [Fact]
    public async Task BranchIsolation_WorksCorrectly()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        var branch2 = new Branch(setup.Org.Id, "Branch 2", "B2");
        _dbContext.Branches.Add(branch2);
        await _dbContext.SaveChangesAsync();
        
        // B1
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 1000m, setup.Branch);
        // B2
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V02", new DateOnly(2026, 4, 6), setup.Bank, setup.Fee, 500m, branch2);
        
        _dbContext.ChangeTracker.Clear();

        // Query B1
        var queryB1 = new GetTrialBalanceQuery(
            setup.Org.Id, setup.Fy.Id, new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30), BranchId: setup.Branch.Id);
        var resB1 = await _handler.Handle(queryB1, CancellationToken.None);
        
        Assert.True(resB1.IsBalanced);
        Assert.Equal(1000m, resB1.TotalPeriodDebits);
        
        // Query B2
        var queryB2 = queryB1 with { BranchId = branch2.Id };
        var resB2 = await _handler.Handle(queryB2, CancellationToken.None);
        
        Assert.True(resB2.IsBalanced);
        Assert.Equal(500m, resB2.TotalPeriodDebits);
    }

    [Fact]
    public async Task GeneralLedgerConsistencyTest_ValuesMatchExactly()
    {
        var setup = await SetupBasicInfrastructureAsync();
        
        // Provide some varied activity
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2026, 4, 5), setup.Cash, setup.Fee, 10000m);
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V02", new DateOnly(2026, 4, 15), setup.Bank, setup.Cash, 5000m);
        await CreateAndPostJournalAsync(setup.Org, setup.Fy, setup.Period, "V03", new DateOnly(2026, 4, 25), setup.Salary, setup.Bank, 2000m);
        
        _dbContext.ChangeTracker.Clear();

        var tbQuery = new GetTrialBalanceQuery(
            setup.Org.Id, setup.Fy.Id, new DateOnly(2026, 4, 10), new DateOnly(2026, 4, 30));

        var tbResult = await _handler.Handle(tbQuery, CancellationToken.None);

        var glReader = new LedgerStatementReader(_dbContext);
        var glHandler = new GetLedgerStatementQueryHandler(glReader);

        foreach (var tbRow in tbResult.Rows)
        {
            var glQuery = new GetLedgerStatementQuery
            {
                OrganizationId = setup.Org.Id,
                FinancialYearId = setup.Fy.Id,
                LedgerAccountId = tbRow.LedgerAccountId,
                FromDate = tbQuery.FromDate,
                ToDate = tbQuery.ToDate
            };
            
            var glResult = await glHandler.HandleAsync(glQuery);
            
            Assert.Equal(tbRow.OpeningBalance.Amount, glResult.OpeningBalance.Amount);
            Assert.Equal(tbRow.OpeningBalance.Side, glResult.OpeningBalance.Side);
            
            Assert.Equal(tbRow.TotalDebits, glResult.TotalDebits);
            Assert.Equal(tbRow.TotalCredits, glResult.TotalCredits);
            
            Assert.Equal(tbRow.ClosingBalance.Amount, glResult.ClosingBalance.Amount);
            Assert.Equal(tbRow.ClosingBalance.Side, glResult.ClosingBalance.Side);
        }
    }
}
