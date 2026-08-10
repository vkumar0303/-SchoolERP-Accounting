using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Queries.Accounting.BalanceSheet;
using SchoolERP.Application.Queries.Accounting.Ledger;
using SchoolERP.Application.Queries.Accounting.ProfitAndLoss;
using SchoolERP.Application.Queries.Accounting.TrialBalance;
using SchoolERP.Domain.Accounting;

using SchoolERP.Infrastructure.Persistence;
using SchoolERP.Infrastructure.Queries.Accounting;
using System.Diagnostics;
using Xunit;

namespace SchoolERP.IntegrationTests.Queries.Accounting;

public class AccountingStressTests : IAsyncLifetime
{
    private SchoolErpDbContext _dbContext = null!;
    private readonly string _connectionString = "Server=(localdb)\\mssqllocaldb;Database=SchoolERP_Accounting_StressTest;Trusted_Connection=True;MultipleActiveResultSets=true";

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<SchoolErpDbContext>()
            .UseSqlServer(_connectionString)
            .Options;

        _dbContext = new SchoolErpDbContext(options);
        await _dbContext.Database.MigrateAsync();
    }

    public async Task DisposeAsync()
    {
        if (_dbContext != null)
        {
            await _dbContext.Database.EnsureDeletedAsync();
            await _dbContext.DisposeAsync();
        }
    }

    private async Task<(Organization Org, FinancialYear Fy, AccountingPeriod Period, Branch MainBranch, Branch CampusB, 
        LedgerAccount Cash, LedgerAccount Bank, LedgerAccount BankLoan, LedgerAccount Capital, 
        LedgerAccount FeeIncome, LedgerAccount TransportIncome, LedgerAccount SalaryExpense, LedgerAccount ElectricityExpense)> SetupEnvironmentAsync()
    {
        var org = new Organization("Stress Test Org");
        var mainBranch = new Branch(org.Id, "Main Branch", "MB");
        var campusB = new Branch(org.Id, "Campus B", "CB");

        var fy = org.AddFinancialYear("2023", new DateOnly(2023, 4, 1), new DateOnly(2024, 3, 31));
        var period = fy.AddPeriod("Year", new DateOnly(2023, 4, 1), new DateOnly(2024, 3, 31));

        var assetGroup = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var cashAcc = org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);
        var bankAcc = org.AddLedgerAccount(assetGroup, "1002", "Bank", null, false, true);

        var liabilityGroup = org.AddRootAccountGroup("2000", "Liabilities", null, AccountType.Liability);
        var loanAcc = org.AddLedgerAccount(liabilityGroup, "2001", "Bank Loan", null, false, true);

        var equityGroup = org.AddRootAccountGroup("3000", "Equity", null, AccountType.Equity);
        var capitalAcc = org.AddLedgerAccount(equityGroup, "3001", "Capital", null, false, true);

        var incomeGroup = org.AddRootAccountGroup("4000", "Income", null, AccountType.Income);
        var feeAcc = org.AddLedgerAccount(incomeGroup, "4001", "Fee Income", null, false, true);
        var transportAcc = org.AddLedgerAccount(incomeGroup, "4002", "Transport Income", null, false, true);

        var expenseGroup = org.AddRootAccountGroup("5000", "Expenses", null, AccountType.Expense);
        var salaryAcc = org.AddLedgerAccount(expenseGroup, "5001", "Salary Expense", null, false, true);
        var elecAcc = org.AddLedgerAccount(expenseGroup, "5002", "Electricity Expense", null, false, true);

        _dbContext.Organizations.Add(org);
        _dbContext.Branches.AddRange(mainBranch, campusB);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        return (org, fy, period, mainBranch, campusB, cashAcc, bankAcc, loanAcc, capitalAcc, feeAcc, transportAcc, salaryAcc, elecAcc);
    }

    private async Task<(Voucher Voucher, JournalEntry Journal)> PostJournalAsync(
        Organization org, FinancialYear fy, AccountingPeriod period, string vNo, DateOnly vDate,
        LedgerAccount debitAcc, LedgerAccount creditAcc, decimal amount, Branch branch, string user = "tester")
    {
        var voucher = new Voucher(org, fy, period, vNo, VoucherType.Journal, vDate, $"Stress test {vNo}", user, branch);
        voucher.Submit(user);
        voucher.Approve(user);

        var journal = JournalEntry.CreateFromVoucher(voucher, $"Desc {vNo}");
        journal.AddDebitLine(debitAcc, amount, "Debit");
        journal.AddCreditLine(creditAcc, amount, "Credit");
        journal.Finalize(fy, period);

        var postedAt = DateTimeOffset.UtcNow;
        journal.Post(user, postedAt);
        voucher.MarkPosted(user, postedAt);

        _dbContext.Vouchers.Add(voucher);
        _dbContext.JournalEntries.Add(journal);
        await _dbContext.SaveChangesAsync();

        return (voucher, journal);
    }

    [Fact]
    public async Task EndToEnd_StressTest_ShouldKeepEngineMathematicallyConsistent()
    {
        var setup = await SetupEnvironmentAsync();
        var stopWatch = Stopwatch.StartNew();

        // --- TRANSACTIONS ---
        
        // 1. Opening Capital (Apr 1) - Cash Dr, Capital Cr: 40000 (Main)
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V01", new DateOnly(2023, 4, 1), setup.Cash, setup.Capital, 40000m, setup.MainBranch);
        
        // 2. Bank Loan (Apr 2) - Bank Dr, Bank Loan Cr: 60000 (Main)
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V02", new DateOnly(2023, 4, 2), setup.Bank, setup.BankLoan, 60000m, setup.MainBranch);
        
        // 3. Fee Collection (May 1) - Bank Dr, Fee Income Cr: 15000 (Main)
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V03", new DateOnly(2023, 5, 1), setup.Bank, setup.FeeIncome, 15000m, setup.MainBranch);
        
        // 4. Fee Collection Campus B (May 5) - Cash Dr, Fee Income Cr: 5000 (Campus B)
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V04", new DateOnly(2023, 5, 5), setup.Cash, setup.FeeIncome, 5000m, setup.CampusB);
        
        // 5. Salary Payment (Jun 1) - Salary Dr, Bank Cr: 8000 (Main)
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V05", new DateOnly(2023, 6, 1), setup.SalaryExpense, setup.Bank, 8000m, setup.MainBranch);
        
        // 6. Contra Entry (Jun 10) - Bank Dr, Cash Cr: 10000 (Main)
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V06", new DateOnly(2023, 6, 10), setup.Bank, setup.Cash, 10000m, setup.MainBranch);
        
        // 7. Electricity Payment (Jul 1) - Electricity Dr, Cash Cr: 2000 (Main)
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V07", new DateOnly(2023, 7, 1), setup.ElectricityExpense, setup.Cash, 2000m, setup.MainBranch);
        
        // 8. Loan Repayment (Aug 1) - Bank Loan Dr, Bank Cr: 5000 (Main)
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V08", new DateOnly(2023, 8, 1), setup.BankLoan, setup.Bank, 5000m, setup.MainBranch);
        
        // 9. Fee Refund (Sep 1) - Fee Income Dr, Cash Cr: 1000 (Campus B)
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V09", new DateOnly(2023, 9, 1), setup.FeeIncome, setup.Cash, 1000m, setup.CampusB);
        
        // 10. Duplicate Fee Collection (Sep 15) - Bank Dr, Fee Income Cr: 2000 (Main)
        var (dupVoucher, dupJournal) = await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V10", new DateOnly(2023, 9, 15), setup.Bank, setup.FeeIncome, 2000m, setup.MainBranch);
        
        var reversedAt = DateTimeOffset.UtcNow;
        var reversalVoucher = Voucher.CreateReversal(dupVoucher, setup.Fy, setup.Period, "V11-REV", new DateOnly(2023, 9, 16), "Mistake", "tester");
        reversalVoucher.Submit("tester");
        reversalVoucher.Approve("tester");
        
        var reversalJournal = dupJournal.CreateReversal("tester", "Mistake");
        reversalJournal.Finalize(setup.Fy, setup.Period);
        
        reversalJournal.Post("tester", reversedAt);
        reversalVoucher.MarkPosted("tester", reversedAt);
        
        dupVoucher.MarkReversed(reversalVoucher.Id, "tester", reversedAt, "Mistake");
        dupJournal.MarkReversed(reversalJournal.Id, "tester", reversedAt);
        
        _dbContext.Vouchers.Add(reversalVoucher);
        _dbContext.JournalEntries.Add(reversalJournal);
        await _dbContext.SaveChangesAsync();

        // 12. Compound Journal (Sep 20) - Bank Dr: 20000, Fee Income Cr: 18000, Transport Income Cr: 2000
        var compVoucher = new Voucher(setup.Org, setup.Fy, setup.Period, "V12", VoucherType.Journal, new DateOnly(2023, 9, 20), "Compound", "tester", setup.MainBranch);
        compVoucher.Submit("tester");
        compVoucher.Approve("tester");
        var compJournal = JournalEntry.CreateFromVoucher(compVoucher, "Compound Journal");
        compJournal.AddDebitLine(setup.Bank, 20000m, "Debit");
        compJournal.AddCreditLine(setup.FeeIncome, 18000m, "Credit");
        compJournal.AddCreditLine(setup.TransportIncome, 2000m, "Credit");
        compJournal.Finalize(setup.Fy, setup.Period);
        var postedAt = DateTimeOffset.UtcNow;
        compJournal.Post("tester", postedAt);
        compVoucher.MarkPosted("tester", postedAt);
        _dbContext.Vouchers.Add(compVoucher);
        _dbContext.JournalEntries.Add(compJournal);
        await _dbContext.SaveChangesAsync();

        // 13. Abnormal Balance Scenario
        // Make an overdrawn bank situation: Salary Dr 100000, Bank Cr 100000
        await PostJournalAsync(setup.Org, setup.Fy, setup.Period, "V13", new DateOnly(2023, 10, 1), setup.SalaryExpense, setup.Bank, 100000m, setup.MainBranch);

        _dbContext.ChangeTracker.Clear();

        // --- VERIFICATIONS ---

        // Expected final balances based on calculations:
        // Cash:
        // +40000 (1) +5000 (4) -10000 (6) -2000 (7) -1000 (9) = 32000 Debit
        //
        // Bank:
        // +60000 (2) +15000 (3) -8000 (5) +10000 (6) -5000 (8) +2000 (10) -2000 (11) +20000 (12) -100000 (13) 
        // = -8000 Debit -> 8000 Credit (Abnormal!)
        //
        // Bank Loan:
        // +60000 Cr (2) -5000 Dr (8) = 55000 Credit
        //
        // Capital:
        // +40000 Cr (1) = 40000 Credit
        //
        // Fee Income:
        // +15000 Cr (3) +5000 Cr (4) -1000 Dr (9) +2000 Cr (10) -2000 Dr (11) +18000 Cr (12) = 37000 Credit
        //
        // Transport Income:
        // +2000 Cr (12) = 2000 Credit
        //
        // Salary Expense:
        // +8000 Dr (5) +100000 Dr (13) = 108000 Debit
        //
        // Electricity Expense:
        // +2000 Dr (7) = 2000 Debit

        // A. General Ledger
        var glReader = new LedgerStatementReader(_dbContext);
        var glHandler = new GetLedgerStatementQueryHandler(glReader);

        var cashGl = await glHandler.HandleAsync(new GetLedgerStatementQuery { OrganizationId = setup.Org.Id, FinancialYearId = setup.Fy.Id, LedgerAccountId = setup.Cash.Id, FromDate = new DateOnly(2023, 4, 1), ToDate = new DateOnly(2023, 12, 31) });
        Assert.Equal(45000m, cashGl.TotalDebits);
        Assert.Equal(13000m, cashGl.TotalCredits);
        Assert.Equal(32000m, cashGl.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, cashGl.ClosingBalance.Side);

        var bankGl = await glHandler.HandleAsync(new GetLedgerStatementQuery { OrganizationId = setup.Org.Id, FinancialYearId = setup.Fy.Id, LedgerAccountId = setup.Bank.Id, FromDate = new DateOnly(2023, 4, 1), ToDate = new DateOnly(2023, 12, 31) });
        Assert.Equal(107000m, bankGl.TotalDebits);
        Assert.Equal(115000m, bankGl.TotalCredits);
        Assert.Equal(8000m, bankGl.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Credit, bankGl.ClosingBalance.Side); // Abnormal

        var feeGl = await glHandler.HandleAsync(new GetLedgerStatementQuery { OrganizationId = setup.Org.Id, FinancialYearId = setup.Fy.Id, LedgerAccountId = setup.FeeIncome.Id, FromDate = new DateOnly(2023, 4, 1), ToDate = new DateOnly(2023, 12, 31) });
        Assert.Equal(3000m, feeGl.TotalDebits);
        Assert.Equal(40000m, feeGl.TotalCredits);
        Assert.Equal(37000m, feeGl.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Credit, feeGl.ClosingBalance.Side);

        // B. Trial Balance
        var tbReader = new TrialBalanceReader(_dbContext);
        var tbHandler = new GetTrialBalanceQueryHandler(tbReader);
        var tbResult = await tbHandler.Handle(new GetTrialBalanceQuery(setup.Org.Id, setup.Fy.Id, new DateOnly(2023, 4, 1), new DateOnly(2023, 12, 31)), default);

        Assert.True(tbResult.IsBalanced);
        Assert.Equal(tbResult.TotalPeriodDebits, tbResult.TotalPeriodCredits);
        Assert.Equal(tbResult.TotalClosingDebits, tbResult.TotalClosingCredits);
        
        var bankTb = tbResult.Rows.Single(r => r.LedgerAccountId == setup.Bank.Id);
        Assert.Equal(8000m, bankTb.ClosingBalance.Amount);
        Assert.Equal(AccountingBalanceSide.Credit, bankTb.ClosingBalance.Side);
        bool isAbnormalBankTb = (bankTb.ClosingBalance.Side == AccountingBalanceSide.Credit && bankTb.NormalBalance == NormalBalance.Debit) || (bankTb.ClosingBalance.Side == AccountingBalanceSide.Debit && bankTb.NormalBalance == NormalBalance.Credit);
        Assert.True(isAbnormalBankTb);

        // C. Profit & Loss
        var plReader = new ProfitAndLossReader(_dbContext);
        var plHandler = new GetProfitAndLossQueryHandler(plReader);
        var plResult = await plHandler.Handle(new GetProfitAndLossQuery(setup.Org.Id, setup.Fy.Id, new DateOnly(2023, 4, 1), new DateOnly(2023, 12, 31)), default);

        Assert.Equal(39000m, plResult.TotalIncome);
        Assert.Equal(110000m, plResult.TotalExpense);
        Assert.Equal(ProfitAndLossResultType.Loss, plResult.ResultType);
        Assert.Equal(71000m, plResult.NetAmount);

        // D. Balance Sheet
        var bsReader = new SchoolERP.Application.Queries.Accounting.BalanceSheetReader(_dbContext);
        var bsHandler = new GetBalanceSheetQueryHandler(bsReader);
        var bsResult = await bsHandler.Handle(new GetBalanceSheetQuery(setup.Org.Id, setup.Fy.Id, new DateOnly(2023, 12, 31)), default);

        Assert.True(bsResult.IsBalanced);
        Assert.True(bsResult.AccountingEquationSatisfied);
        Assert.Equal(0m, bsResult.Difference);

        // Bank is an asset but has credit balance -> it reduces total assets
        // Assets: Cash (32000) - Bank (8000) = 24000
        Assert.Equal(24000m, bsResult.TotalAssets);
        
        // Liabilities: Loan (55000)
        Assert.Equal(55000m, bsResult.Liabilities.SectionTotal);

        // Equity: Capital (40000) - Net Loss (71000) = -31000
        Assert.Equal(-31000m, bsResult.Equity.SectionTotal);

        Assert.Equal(24000m, bsResult.TotalLiabilitiesAndEquity);

        // Check CYP
        var cypBs = bsResult.Equity.RootGroups.SelectMany(g => g.Accounts).Single(a => a.AccountCode == "CYP");
        Assert.Equal(71000m, cypBs.Balance.Amount);
        Assert.Equal(AccountingBalanceSide.Debit, cypBs.Balance.Side);

        // Cross-Report Consistency
        Assert.Equal(cashGl.ClosingBalance.Amount, tbResult.Rows.Single(r => r.LedgerAccountId == setup.Cash.Id).ClosingBalance.Amount);
        Assert.Equal(plResult.NetAmount, cypBs.Balance.Amount);
        Assert.Equal(plResult.ResultType == ProfitAndLossResultType.Profit ? AccountingBalanceSide.Credit : AccountingBalanceSide.Debit, cypBs.Balance.Side);

        // Branch Isolation (Campus B only)
        var cbPl = await plHandler.Handle(new GetProfitAndLossQuery(setup.Org.Id, setup.Fy.Id, new DateOnly(2023, 4, 1), new DateOnly(2023, 12, 31), setup.CampusB.Id), default);
        
        // Campus B Fee Income: 5000 - 1000 = 4000
        Assert.Equal(4000m, cbPl.TotalIncome);
        Assert.Equal(0m, cbPl.TotalExpense);
        Assert.Equal(ProfitAndLossResultType.Profit, cbPl.ResultType);
        Assert.Equal(4000m, cbPl.NetAmount);

        var cbBs = await bsHandler.Handle(new GetBalanceSheetQuery(setup.Org.Id, setup.Fy.Id, new DateOnly(2023, 12, 31), setup.CampusB.Id), default);
        Assert.True(cbBs.IsBalanced);
        
        // Assets in Campus B: Cash = 5000 - 1000 = 4000
        Assert.Equal(4000m, cbBs.TotalAssets);
        // CYP for Campus B = 4000
        Assert.Equal(4000m, cbBs.Equity.SectionTotal);
        Assert.Equal(4000m, cbBs.TotalLiabilitiesAndEquity);
        Assert.True(cbBs.AccountingEquationSatisfied);
        
        stopWatch.Stop();
        Console.WriteLine($"Stress Test executed in {stopWatch.ElapsedMilliseconds} ms");
        Console.WriteLine($"Journal entries generated: {await _dbContext.JournalEntries.CountAsync()}");
        Console.WriteLine($"Journal lines generated: {await _dbContext.JournalEntryLines.CountAsync()}");
    }
}
