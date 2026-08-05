using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Tests;

public class AccountingPostingServiceTests
{
    private (Organization, FinancialYear, AccountingPeriod) SetupOrgAndPeriod()
    {
        var org = new Organization("TESTORG", "Test Organization");
        var fy = org.AddFinancialYear("FY23-24", new DateOnly(2023, 4, 1), new DateOnly(2024, 3, 31));
        var period = fy.AddPeriod("April 2023", new DateOnly(2023, 4, 1), new DateOnly(2023, 4, 30));
        return (org, fy, period);
    }

    private Voucher GetApprovedVoucher(Organization org, FinancialYear fy, AccountingPeriod period)
    {
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Journal, new DateOnly(2023, 4, 15), "Test Narration", "user1");
        voucher.Submit("user1");
        voucher.Approve("user2");
        return voucher;
    }

    private LedgerAccount GetLedgerAccount(Organization org, AccountType type, string uniqueSuffix, bool allowDirectPosting = true)
    {
        var group = org.AddRootAccountGroup($"G_{uniqueSuffix}", $"Group {uniqueSuffix}", null, type);
        return org.AddLedgerAccount(group, $"A_{uniqueSuffix}", $"Account {uniqueSuffix}", null, false, allowDirectPosting);
    }

    private (Organization, FinancialYear, AccountingPeriod, Voucher, JournalEntry, LedgerAccount, LedgerAccount) SetupValidJournal()
    {
        var (org, fy, period) = SetupOrgAndPeriod();
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test Journal");

        var debitAccount = GetLedgerAccount(org, AccountType.Expense, Guid.NewGuid().ToString("N").Substring(0, 8));
        var creditAccount = GetLedgerAccount(org, AccountType.Asset, Guid.NewGuid().ToString("N").Substring(0, 8));

        journal.AddDebitLine(debitAccount, 1000.50m, "Debit Line");
        journal.AddCreditLine(creditAccount, 1000.50m, "Credit Line");

        journal.Finalize(fy, period);

        return (org, fy, period, voucher, journal, debitAccount, creditAccount);
    }

    [Fact]
    public void Post_SuccessfulPosting_UpdatesStatusAndMetadata()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount) = SetupValidJournal();
        var ledgers = new[] { debitAccount, creditAccount };

        var service = new AccountingPostingService();
        service.Post(voucher, journal, fy, period, ledgers, "postingUser");

        Assert.Equal(VoucherStatus.Posted, voucher.Status);
        Assert.Equal(JournalEntryStatus.Posted, journal.Status);
        
        Assert.Equal("postingUser", voucher.PostedBy);
        Assert.Equal("postingUser", journal.PostedBy);
        
        Assert.NotNull(voucher.PostedAt);
        Assert.NotNull(journal.PostedAt);
        Assert.Equal(voucher.PostedAt, journal.PostedAt);
    }

    [Fact]
    public void Post_NullArguments_ThrowsException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount) = SetupValidJournal();
        var ledgers = new[] { debitAccount, creditAccount };
        var service = new AccountingPostingService();

        Assert.Throws<ArgumentNullException>(() => service.Post(null!, journal, fy, period, ledgers, "user"));
        Assert.Throws<ArgumentNullException>(() => service.Post(voucher, null!, fy, period, ledgers, "user"));
        Assert.Throws<ArgumentNullException>(() => service.Post(voucher, journal, null!, period, ledgers, "user"));
        Assert.Throws<ArgumentNullException>(() => service.Post(voucher, journal, fy, null!, ledgers, "user"));
        
        var exLedger = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, null!, "user"));
        Assert.Equal("Ledger accounts must be supplied.", exLedger.Message);

        var exUser = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, ledgers, ""));
        Assert.Equal("User ID cannot be blank.", exUser.Message);
    }

    [Fact]
    public void Post_VoucherNotApproved_ThrowsDomainException()
    {
        var (org, fy, period) = SetupOrgAndPeriod();
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Journal, new DateOnly(2023, 4, 15), "Test Narration", "user1");
        
        var journal = JournalEntry.CreateFromVoucher(GetApprovedVoucher(org, fy, period), "Test"); // dummy approved
        
        var ledgers = new List<LedgerAccount>();
        var service = new AccountingPostingService();

        var ex = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, ledgers, "user"));
        Assert.Contains("Must be Approved", ex.Message);
    }

    [Fact]
    public void Post_JournalNotFinalized_ThrowsDomainException()
    {
        var (org, fy, period, voucher, journalDummy, debitDummy, creditDummy) = SetupValidJournal();
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test Journal");

        var debitAccount = GetLedgerAccount(org, AccountType.Expense, "D1");
        journal.AddDebitLine(debitAccount, 100m, "Debit");

        var service = new AccountingPostingService();
        var ledgers = new[] { debitAccount };

        var ex = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, ledgers, "user"));
        Assert.Contains("Must be Finalized", ex.Message);
    }

    [Fact]
    public void Post_AlreadyPosted_ThrowsDomainException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount) = SetupValidJournal();
        var ledgers = new[] { debitAccount, creditAccount };

        var service = new AccountingPostingService();
        service.Post(voucher, journal, fy, period, ledgers, "user");

        var ex = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, ledgers, "user2"));
        Assert.Contains("Cannot post a voucher in 'Posted' status", ex.Message);
    }

    [Fact]
    public void Post_MismatchedVoucherAndJournal_ThrowsDomainException()
    {
        var (org, fy, period, voucher1, journal1, debit1, credit1) = SetupValidJournal();
        var voucher2 = GetApprovedVoucher(org, fy, period);
        
        var ledgers = new[] { debit1, credit1 };
        var service = new AccountingPostingService();

        var ex = Assert.Throws<DomainException>(() => service.Post(voucher2, journal1, fy, period, ledgers, "user"));
        Assert.Equal("JournalEntry does not belong to the supplied Voucher.", ex.Message);
    }

    [Fact]
    public void Post_FinancialYearNotOpen_ThrowsDomainException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount) = SetupValidJournal();
        var ledgers = new[] { debitAccount, creditAccount };
        
        fy.BeginClosing();
        // Since fy.Close() requires all periods to be closed, we just leave it in Closing state, 
        // which should still throw since it's not Open.
        
        var service = new AccountingPostingService();
        var ex = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, ledgers, "user"));
        Assert.Contains("Must be Open", ex.Message);
        
        // Assert atomicity
        Assert.Equal(VoucherStatus.Approved, voucher.Status);
        Assert.Equal(JournalEntryStatus.Finalized, journal.Status);
    }

    [Fact]
    public void Post_AccountingPeriodLocked_ThrowsDomainException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount) = SetupValidJournal();
        var ledgers = new[] { debitAccount, creditAccount };
        
        period.Lock();
        
        var service = new AccountingPostingService();
        var ex = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, ledgers, "user"));
        Assert.Contains("Must be Open", ex.Message);
    }

    [Fact]
    public void Post_MissingLedgerAccount_ThrowsDomainException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount) = SetupValidJournal();
        
        var ledgers = new[] { debitAccount }; // creditAccount is missing
        
        var service = new AccountingPostingService();
        var ex = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, ledgers, "user"));
        Assert.Contains("was not supplied", ex.Message);
    }

    [Fact]
    public void Post_DuplicateLedgerAccountSupplied_ThrowsDomainException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount) = SetupValidJournal();
        
        var ledgers = new[] { debitAccount, creditAccount, debitAccount }; // debitAccount duplicated
        
        var service = new AccountingPostingService();
        var ex = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, ledgers, "user"));
        Assert.Equal("Duplicate ledger accounts supplied in the collection.", ex.Message);
    }

    [Fact]
    public void Post_LedgerAccountDeactivated_ThrowsDomainException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount) = SetupValidJournal();
        
        debitAccount.Deactivate();
        var ledgers = new[] { debitAccount, creditAccount }; 
        
        var service = new AccountingPostingService();
        var ex = Assert.Throws<DomainException>(() => service.Post(voucher, journal, fy, period, ledgers, "user"));
        Assert.Contains("is inactive", ex.Message);
    }
}
