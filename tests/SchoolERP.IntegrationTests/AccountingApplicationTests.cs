using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using SchoolERP.Application.Accounting.Commands;
using SchoolERP.Application.Accounting.Handlers;
using SchoolERP.Application.Exceptions;
using SchoolERP.Domain.Accounting;
using SchoolERP.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SchoolERP.IntegrationTests;

public class AccountingApplicationTests : IAsyncLifetime
{
    private readonly string _databaseName;
    private readonly string _connectionString;
    private SchoolErpDbContext _dbContext = null!;
    private AccountingTransactionManager _transactionManager = null!;

    public AccountingApplicationTests()
    {
        _databaseName = $"SchoolERP_Accounting_AppTest_{Guid.NewGuid()}";
        _connectionString = $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true";
    }

    public async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<SchoolErpDbContext>()
            .UseSqlServer(_connectionString)
            .Options;

        _dbContext = new SchoolErpDbContext(options);
        await _dbContext.Database.MigrateAsync();
        
        _transactionManager = new AccountingTransactionManager(_dbContext);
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
    public async Task PostVoucherHandler_Succeeds()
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

        _dbContext.Vouchers.Add(voucher);
        _dbContext.JournalEntries.Add(journal);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var handler = new PostVoucherHandler(_dbContext, _transactionManager, new AccountingPostingService());
        var command = new PostVoucherCommand { VoucherId = voucher.Id, UserId = "user3" };

        // Act
        await handler.HandleAsync(command, CancellationToken.None);

        // Assert
        var loadedVoucher = await _dbContext.GetVoucherAsync(voucher.Id);
        var loadedJournal = await _dbContext.GetJournalEntryWithLinesAsync(voucher.Id);

        Assert.NotNull(loadedVoucher);
        Assert.NotNull(loadedJournal);
        Assert.Equal(VoucherStatus.Posted, loadedVoucher!.Status);
        Assert.Equal(JournalEntryStatus.Posted, loadedJournal!.Status);
        Assert.Equal("user3", loadedVoucher.PostedBy);
    }

    [Fact]
    public async Task ReverseVoucherHandler_Succeeds()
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

        _dbContext.Vouchers.Add(voucher);
        _dbContext.JournalEntries.Add(journal);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();

        var handler = new ReverseVoucherHandler(_dbContext, _transactionManager, new AccountingReversalService());
        var command = new ReverseVoucherCommand
        {
            OriginalVoucherId = voucher.Id,
            TargetFinancialYearId = fy.Id,
            TargetAccountingPeriodId = period.Id,
            ReversalVoucherNumber = "JV-002-REV",
            ReversalDate = new DateOnly(2026, 1, 16),
            UserId = "user4",
            Reason = "Wrong entry"
        };

        // Act
        await handler.HandleAsync(command, CancellationToken.None);

        // Assert
        var loadedVoucher = await _dbContext.GetVoucherAsync(voucher.Id);
        Assert.NotNull(loadedVoucher);
        Assert.Equal(VoucherStatus.Reversed, loadedVoucher!.Status);
        
        var revVoucherId = loadedVoucher.ReversedByVoucherId;
        Assert.NotNull(revVoucherId);

        var revVoucher = await _dbContext.GetVoucherAsync(revVoucherId.Value);
        Assert.NotNull(revVoucher);
        Assert.Equal("JV-002-REV", revVoucher!.VoucherNumber);
        Assert.Equal(VoucherStatus.Posted, revVoucher.Status);
    }

    [Fact]
    public async Task Concurrency_Exception_Thrown_On_Lost_Update()
    {
        // Arrange
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026", new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        var period = fy.AddPeriod("Jan", new DateOnly(2026, 1, 1), new DateOnly(2026, 1, 31));
        
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var voucher = new Voucher(org, fy, period, "JV-002", VoucherType.Journal, new DateOnly(2026, 1, 15), "Test", "user1");
        _dbContext.Vouchers.Add(voucher);
        await _dbContext.SaveChangesAsync();

        // Act & Assert
        // Create two separate contexts to simulate concurrent users
        var options = new DbContextOptionsBuilder<SchoolErpDbContext>()
            .UseSqlServer(_connectionString)
            .Options;

        using var context1 = new SchoolErpDbContext(options);
        using var context2 = new SchoolErpDbContext(options);

        var voucherInTx1 = await context1.Vouchers.SingleAsync(v => v.Id == voucher.Id);
        var voucherInTx2 = await context2.Vouchers.SingleAsync(v => v.Id == voucher.Id);

        // User 1 updates
        voucherInTx1.Submit("user1");
        await context1.SaveChangesAsync();

        // User 2 tries to update the same record loaded before User 1's save
        voucherInTx2.Submit("user2");
        
        await Assert.ThrowsAsync<AccountingConcurrencyException>(() => context2.SaveChangesAsync());
    }
}
