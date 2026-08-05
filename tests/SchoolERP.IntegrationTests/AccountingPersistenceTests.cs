using Microsoft.EntityFrameworkCore;
using SchoolERP.Domain.Accounting;
using SchoolERP.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace SchoolERP.IntegrationTests;

public class AccountingPersistenceTests : IAsyncLifetime
{
    private readonly string _databaseName;
    private readonly string _connectionString;
    private SchoolErpDbContext _dbContext = null!;

    public AccountingPersistenceTests()
    {
        _databaseName = $"SchoolERP_Accounting_Test_{Guid.NewGuid()}";
        _connectionString = $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true";
    }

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

    [Fact]
    public async Task Can_Persist_Organization_And_ChartOfAccounts()
    {
        // Arrange
        var org = new Organization("Test School", "USD", 1);
        var branch = org.AddBranch("Main Branch", "MAIN");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var period = fy.AddPeriod("Jan 2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        
        var assetGroup = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var cashAccount = org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);

        // Act
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        // Assert
        var loadedOrg = await _dbContext.Organizations
            .Include(o => o.Branches)
            .Include(o => o.FinancialYears).ThenInclude(f => f.Periods)
            .Include(o => o.AccountGroups)
            .Include(o => o.LedgerAccounts)
            .SingleAsync(o => o.Id == org.Id);

        Assert.Equal("Test School", loadedOrg.Name);
        Assert.Single(loadedOrg.Branches);
        Assert.Equal("MAIN", loadedOrg.Branches.First().Code);
        Assert.Single(loadedOrg.FinancialYears);
        Assert.Single(loadedOrg.FinancialYears.First().Periods);
        Assert.Single(loadedOrg.AccountGroups);
        Assert.Single(loadedOrg.LedgerAccounts);
        Assert.Equal("1001", loadedOrg.LedgerAccounts.First().AccountCode);
    }

    [Fact]
    public async Task Can_Persist_Voucher()
    {
        // Arrange
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var period = fy.AddPeriod("Jan", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();
        
        var voucher = new Voucher(org, fy, period, "JV-001", VoucherType.Journal, new DateOnly(2026, 1, 15), "Test Narration", "user1");
        
        // Act
        _dbContext.Vouchers.Add(voucher);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        // Assert
        var loadedVoucher = await _dbContext.Vouchers.SingleAsync(v => v.Id == voucher.Id);
        Assert.Equal("JV-001", loadedVoucher.VoucherNumber);
        Assert.Equal("Test Narration", loadedVoucher.Narration);
        Assert.Equal(VoucherStatus.Draft, loadedVoucher.Status);
    }

    [Fact]
    public async Task Can_Persist_Posted_Transaction()
    {
        // Arrange
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var period = fy.AddPeriod("Jan", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        
        var assetGroup = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var cashAcc = org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);
        var revGroup = org.AddRootAccountGroup("4000", "Revenue", null, AccountType.Income);
        var feeAcc = org.AddLedgerAccount(revGroup, "4001", "Fees", null, false, true);

        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var voucher = new Voucher(org, fy, period, "JV-002", VoucherType.Journal, new DateOnly(2026, 1, 15), "Test", "user1");
        voucher.Submit("user1");
        voucher.Approve("user2");

        var journal = JournalEntry.CreateFromVoucher(voucher, "Test Journal");
        journal.AddDebitLine(cashAcc, 1000m, "Debit Cash");
        journal.AddCreditLine(feeAcc, 1000m, "Credit Fees");
        journal.Finalize(fy, period);

        var postingService = new AccountingPostingService();
        postingService.Post(voucher, journal, fy, period, new[] { cashAcc, feeAcc }, "user3");

        // Act
        _dbContext.Vouchers.Add(voucher);
        _dbContext.JournalEntries.Add(journal);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        // Assert
        var loadedJournal = await _dbContext.JournalEntries
            .Include(j => j.Lines)
            .SingleAsync(j => j.Id == journal.Id);
            
        Assert.Equal(JournalEntryStatus.Posted, loadedJournal.Status);
        Assert.Equal(2, loadedJournal.Lines.Count);
        Assert.Equal(1000m, loadedJournal.TotalDebit);
        Assert.Equal(1000m, loadedJournal.TotalCredit);
    }

    [Fact]
    public async Task Can_Persist_Reversal()
    {
        // Arrange
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var period = fy.AddPeriod("Jan", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        
        var assetGroup = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var cashAcc = org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);
        var revGroup = org.AddRootAccountGroup("4000", "Revenue", null, AccountType.Income);
        var feeAcc = org.AddLedgerAccount(revGroup, "4001", "Fees", null, false, true);

        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var origVoucher = new Voucher(org, fy, period, "JV-ORIG", VoucherType.Journal, new DateOnly(2026, 1, 15), "Orig", "user1");
        origVoucher.Submit("user1");
        origVoucher.Approve("user2");

        var origJournal = JournalEntry.CreateFromVoucher(origVoucher, "Orig Journal");
        origJournal.AddDebitLine(cashAcc, 1000m, "Debit Cash");
        origJournal.AddCreditLine(feeAcc, 1000m, "Credit Fees");
        origJournal.Finalize(fy, period);

        var postingService = new AccountingPostingService();
        postingService.Post(origVoucher, origJournal, fy, period, new[] { cashAcc, feeAcc }, "user3");

        _dbContext.Vouchers.Add(origVoucher);
        _dbContext.JournalEntries.Add(origJournal);
        await _dbContext.SaveChangesAsync();

        var reversalService = new AccountingReversalService();
        var (revVoucher, revJournal) = reversalService.Reverse(
            origVoucher, origJournal, fy, period, new[] { cashAcc, feeAcc }, "JV-REV", new DateOnly(2026, 1, 16), "user4", "Wrong entry");

        // Act
        _dbContext.Vouchers.Add(revVoucher);
        _dbContext.JournalEntries.Add(revJournal);
        // Important: Original voucher & journal are already tracked, their state is updated
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        // Assert
        var loadedOrigVoucher = await _dbContext.Vouchers.SingleAsync(v => v.Id == origVoucher.Id);
        Assert.Equal(VoucherStatus.Reversed, loadedOrigVoucher.Status);
        Assert.Equal(revVoucher.Id, loadedOrigVoucher.ReversedByVoucherId);
        
        var loadedRevJournal = await _dbContext.JournalEntries.Include(j => j.Lines).SingleAsync(j => j.Id == revJournal.Id);
        Assert.Equal(origJournal.Id, loadedRevJournal.ReversalOfJournalEntryId);
        Assert.Equal(JournalEntryStatus.Posted, loadedRevJournal.Status);
        
        var debitLine = loadedRevJournal.Lines.Single(l => l.DebitAmount > 0);
        var creditLine = loadedRevJournal.Lines.Single(l => l.CreditAmount > 0);
        
        // Reversal debit matches original credit
        Assert.Equal(feeAcc.Id, debitLine.LedgerAccountId);
        Assert.Equal(cashAcc.Id, creditLine.LedgerAccountId);
    }

    [Fact]
    public async Task Database_Rejects_Duplicate_Voucher_Business_Key()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var period = fy.AddPeriod("Jan", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var voucher1 = new Voucher(org, fy, period, "JV-001", VoucherType.Journal, new DateOnly(2026, 1, 15), "Test1", "user1");
        _dbContext.Vouchers.Add(voucher1);
        await _dbContext.SaveChangesAsync();

        var voucher2 = new Voucher(org, fy, period, "JV-001", VoucherType.Journal, new DateOnly(2026, 1, 16), "Test2", "user2");
        _dbContext.Vouchers.Add(voucher2);

        await Assert.ThrowsAsync<DbUpdateException>(() => _dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_Rejects_Second_Journal_For_Same_Voucher()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var period = fy.AddPeriod("Jan", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var voucher = new Voucher(org, fy, period, "JV-001", VoucherType.Journal, new DateOnly(2026, 1, 15), "Test1", "user1");
        voucher.Submit("u");
        voucher.Approve("u");
        _dbContext.Vouchers.Add(voucher);
        await _dbContext.SaveChangesAsync();

        var journal1 = JournalEntry.CreateFromVoucher(voucher, "J1");
        _dbContext.JournalEntries.Add(journal1);
        await _dbContext.SaveChangesAsync();

        var journal2 = JournalEntry.CreateFromVoucher(voucher, "J2");
        var options = new DbContextOptionsBuilder<SchoolErpDbContext>()
            .UseSqlServer(_connectionString)
            .Options;
        
        using var dbContext2 = new SchoolErpDbContext(options);
        dbContext2.JournalEntries.Add(journal2);

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext2.SaveChangesAsync());
    }

    [Fact]
    public async Task Database_Rejects_Invalid_JournalEntryLine_Amounts()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var period = fy.AddPeriod("Jan", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        var assetGroup = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var cashAcc = org.AddLedgerAccount(assetGroup, "1001", "Cash", null, false, true);
        
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var voucher = new Voucher(org, fy, period, "JV-001", VoucherType.Journal, new DateOnly(2026, 1, 15), "Test1", "user1");
        voucher.Submit("u");
        voucher.Approve("u");
        _dbContext.Vouchers.Add(voucher);

        var journal = JournalEntry.CreateFromVoucher(voucher, "J1");
        _dbContext.JournalEntries.Add(journal);
        await _dbContext.SaveChangesAsync();
        
        // We bypass domain validation by explicitly executing raw SQL, to prove the database constraint rejects it.
        // Or we use reflection to set properties since domain correctly prevents it.
        // Raw SQL is cleaner to test database constraints.
        
        var ex = await Assert.ThrowsAsync<Microsoft.Data.SqlClient.SqlException>(async () => 
        {
            await _dbContext.Database.ExecuteSqlRawAsync(
                "INSERT INTO JournalEntryLines (Id, JournalEntryId, LedgerAccountId, Description, DebitAmount, CreditAmount, CreatedAt, UpdatedAt) " +
                "VALUES (NEWID(), {0}, {1}, 'Test', 100, 100, GETUTCDATE(), GETUTCDATE())", 
                journal.Id, cashAcc.Id);
        });

        Assert.Contains("CK_JournalEntryLine_DebitCredit", ex.Message);
    }
}
