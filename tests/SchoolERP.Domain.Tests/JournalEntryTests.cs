using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Domain.Tests;

public class JournalEntryTests
{
    private Organization GetValidOrganization()
    {
        return new Organization("Test Org", "INR", 4);
    }

    private FinancialYear GetValidFinancialYear(Organization org)
    {
        return org.AddFinancialYear("2025-26", new DateOnly(2025, 4, 1), new DateOnly(2026, 3, 31));
    }

    private AccountingPeriod GetValidAccountingPeriod(FinancialYear fy)
    {
        return fy.AddPeriod("April 2025", new DateOnly(2025, 4, 1), new DateOnly(2025, 4, 30));
    }

    private Voucher GetApprovedVoucher(Organization org, FinancialYear fy, AccountingPeriod period)
    {
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Journal, date, "Test voucher", "User1");
        voucher.Submit("User2");
        voucher.Approve("User3");
        return voucher;
    }

    private LedgerAccount GetDirectPostingAccount(Organization org, AccountType type)
    {
        string uniqueCode = Guid.NewGuid().ToString("N").Substring(0, 8);
        var group = org.AddRootAccountGroup($"G1_{uniqueCode}", "Test Group", null, type);
        return org.AddLedgerAccount(group, $"A1_{uniqueCode}", "Test Account", null, false, true);
    }

    private LedgerAccount GetControlAccount(Organization org, AccountType type)
    {
        string uniqueCode = Guid.NewGuid().ToString("N").Substring(0, 8);
        var group = org.AddRootAccountGroup($"G2_{uniqueCode}", "Control Group", null, type);
        return org.AddLedgerAccount(group, $"A2_{uniqueCode}", "Control Account", null, true, false);
    }

    [Fact]
    public void CreateFromVoucher_ApprovedVoucher_CreatesJournalEntry()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var description = "Test journal description";

        var journal = JournalEntry.CreateFromVoucher(voucher, description);

        Assert.Equal(org.Id, journal.OrganizationId);
        Assert.Equal(voucher.Id, journal.VoucherId);
        Assert.Equal(fy.Id, journal.FinancialYearId);
        Assert.Equal(period.Id, journal.AccountingPeriodId);
        Assert.Equal(voucher.VoucherDate, journal.JournalDate);
        Assert.Equal(description, journal.Description);
        Assert.Equal(JournalEntryStatus.Draft, journal.Status);
        Assert.Empty(journal.Lines);
        
        // Ensure voucher status remains approved
        Assert.Equal(VoucherStatus.Approved, voucher.Status);
    }

    [Theory]
    [InlineData(VoucherStatus.Draft)]
    [InlineData(VoucherStatus.Submitted)]
    [InlineData(VoucherStatus.Rejected)]
    [InlineData(VoucherStatus.Cancelled)]
    public void CreateFromVoucher_UnapprovedVoucher_ThrowsDomainException(VoucherStatus invalidStatus)
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Journal, new DateOnly(2025, 4, 15), "Test", "User1");

        if (invalidStatus == VoucherStatus.Submitted || invalidStatus == VoucherStatus.Rejected || invalidStatus == VoucherStatus.Cancelled)
            voucher.Submit("User2");
        
        if (invalidStatus == VoucherStatus.Rejected)
            voucher.Reject("User3", "Reason");
            
        if (invalidStatus == VoucherStatus.Cancelled)
            voucher.Cancel("User3", "Reason");

        Assert.Throws<DomainException>(() => JournalEntry.CreateFromVoucher(voucher, "Test description"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void CreateFromVoucher_BlankDescription_ThrowsDomainException(string? invalidDescription)
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);

        Assert.Throws<DomainException>(() => JournalEntry.CreateFromVoucher(voucher, invalidDescription!));
    }

    [Fact]
    public void AddDebitLine_ValidAccount_AddsLine()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var account = GetDirectPostingAccount(org, AccountType.Expense);

        journal.AddDebitLine(account, 1000m, "Debit line");

        Assert.Single(journal.Lines);
        var line = journal.Lines.First();
        Assert.Equal(journal.Id, line.JournalEntryId);
        Assert.Equal(account.Id, line.LedgerAccountId);
        Assert.Equal(1000m, line.DebitAmount);
        Assert.Equal(0m, line.CreditAmount);
        Assert.Equal("Debit line", line.Description);
        
        Assert.Equal(1000m, journal.TotalDebit);
        Assert.Equal(0m, journal.TotalCredit);
    }

    [Fact]
    public void AddCreditLine_ValidAccount_AddsLine()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var account = GetDirectPostingAccount(org, AccountType.Income);

        journal.AddCreditLine(account, 1500.50m, "Credit line");

        Assert.Single(journal.Lines);
        var line = journal.Lines.First();
        Assert.Equal(journal.Id, line.JournalEntryId);
        Assert.Equal(account.Id, line.LedgerAccountId);
        Assert.Equal(0m, line.DebitAmount);
        Assert.Equal(1500.50m, line.CreditAmount);
        Assert.Equal("Credit line", line.Description);
        
        Assert.Equal(0m, journal.TotalDebit);
        Assert.Equal(1500.50m, journal.TotalCredit);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void AddDebitLine_InvalidAmount_ThrowsDomainException(decimal invalidAmount)
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var account = GetDirectPostingAccount(org, AccountType.Asset);

        Assert.Throws<DomainException>(() => journal.AddDebitLine(account, invalidAmount, "Line desc"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-50.25)]
    public void AddCreditLine_InvalidAmount_ThrowsDomainException(decimal invalidAmount)
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var account = GetDirectPostingAccount(org, AccountType.Liability);

        Assert.Throws<DomainException>(() => journal.AddCreditLine(account, invalidAmount, "Line desc"));
    }

    [Fact]
    public void AddLine_InactiveAccount_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var account = GetDirectPostingAccount(org, AccountType.Expense);
        
        account.Deactivate();

        Assert.Throws<DomainException>(() => journal.AddDebitLine(account, 100m, "Desc"));
    }

    [Fact]
    public void AddLine_ControlAccount_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var controlAccount = GetControlAccount(org, AccountType.Asset);

        Assert.Throws<DomainException>(() => journal.AddDebitLine(controlAccount, 100m, "Desc"));
    }

    [Fact]
    public void AddLine_CrossOrganizationAccount_ThrowsDomainException()
    {
        var org1 = GetValidOrganization();
        var org2 = new Organization("Org2", "INR", 4);
        var fy = GetValidFinancialYear(org1);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org1, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        
        var crossOrgAccount = GetDirectPostingAccount(org2, AccountType.Asset);

        Assert.Throws<DomainException>(() => journal.AddDebitLine(crossOrgAccount, 100m, "Desc"));
    }

    [Fact]
    public void Finalize_BalancedJournal_UpdatesStatus()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var debitAccount = GetDirectPostingAccount(org, AccountType.Asset);
        var creditAccount = GetDirectPostingAccount(org, AccountType.Income);

        journal.AddDebitLine(debitAccount, 1000m, "Desc1");
        journal.AddCreditLine(creditAccount, 1000m, "Desc2");

        Assert.True(journal.IsBalanced);

        journal.Finalize(fy, period);

        Assert.Equal(JournalEntryStatus.Finalized, journal.Status);
        Assert.NotNull(journal.FinalizedAt);
        Assert.Equal(VoucherStatus.Approved, voucher.Status); // Voucher status undisturbed
    }

    [Fact]
    public void Finalize_UnbalancedJournal_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var debitAccount = GetDirectPostingAccount(org, AccountType.Asset);
        var creditAccount = GetDirectPostingAccount(org, AccountType.Income);

        journal.AddDebitLine(debitAccount, 1000m, "Desc1");
        journal.AddCreditLine(creditAccount, 900m, "Desc2");

        Assert.False(journal.IsBalanced);

        Assert.Throws<DomainException>(() => journal.Finalize(fy, period));
    }

    [Fact]
    public void Finalize_EmptyJournal_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");

        Assert.Throws<DomainException>(() => journal.Finalize(fy, period));
    }

    [Fact]
    public void Finalize_OneLineJournal_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var debitAccount = GetDirectPostingAccount(org, AccountType.Asset);

        journal.AddDebitLine(debitAccount, 1000m, "Desc1");

        Assert.Throws<DomainException>(() => journal.Finalize(fy, period));
    }

    [Fact]
    public void AddLine_AfterFinalization_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var debitAccount = GetDirectPostingAccount(org, AccountType.Asset);
        var creditAccount = GetDirectPostingAccount(org, AccountType.Income);

        journal.AddDebitLine(debitAccount, 1000m, "Desc1");
        journal.AddCreditLine(creditAccount, 1000m, "Desc2");
        journal.Finalize(fy, period);

        Assert.Throws<DomainException>(() => journal.AddDebitLine(debitAccount, 500m, "Desc3"));
        Assert.Throws<DomainException>(() => journal.AddCreditLine(creditAccount, 500m, "Desc4"));
    }

    [Fact]
    public void Finalize_PeriodLocked_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var debitAccount = GetDirectPostingAccount(org, AccountType.Asset);
        var creditAccount = GetDirectPostingAccount(org, AccountType.Income);

        journal.AddDebitLine(debitAccount, 1000m, "Desc1");
        journal.AddCreditLine(creditAccount, 1000m, "Desc2");

        period.Lock(); // Period gets locked before finalization

        Assert.Throws<DomainException>(() => journal.Finalize(fy, period));
    }

    [Fact]
    public void Finalize_FinancialYearClosing_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        var debitAccount = GetDirectPostingAccount(org, AccountType.Asset);
        var creditAccount = GetDirectPostingAccount(org, AccountType.Income);

        journal.AddDebitLine(debitAccount, 1000m, "Desc1");
        journal.AddCreditLine(creditAccount, 1000m, "Desc2");

        fy.BeginClosing(); // FinancialYear enters closing state

        Assert.Throws<DomainException>(() => journal.Finalize(fy, period));
    }

    [Fact]
    public void MultiLineJournal_FinalizationSucceeds()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        
        var bankAccount = GetDirectPostingAccount(org, AccountType.Asset);
        var bankChargesAccount = GetDirectPostingAccount(org, AccountType.Expense);
        var clearingAccount = GetDirectPostingAccount(org, AccountType.Liability);

        journal.AddDebitLine(bankAccount, 19800.25m, "Main transfer");
        journal.AddDebitLine(bankChargesAccount, 199.75m, "Fee");
        journal.AddCreditLine(clearingAccount, 20000.00m, "Settle");

        Assert.Equal(3, journal.Lines.Count);
        Assert.Equal(20000.00m, journal.TotalDebit);
        Assert.Equal(20000.00m, journal.TotalCredit);
        Assert.True(journal.IsBalanced);

        journal.Finalize(fy, period);

        Assert.Equal(JournalEntryStatus.Finalized, journal.Status);
    }
    
    [Fact]
    public void NormalBalance_DoesNotRestrictDebitCredit()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        
        var assetAccount = GetDirectPostingAccount(org, AccountType.Asset); // Normally debit
        var incomeAccount = GetDirectPostingAccount(org, AccountType.Income); // Normally credit

        // Credit an asset
        journal.AddCreditLine(assetAccount, 1000m, "Credit Asset");
        // Debit an income
        journal.AddDebitLine(incomeAccount, 1000m, "Debit Income");
        
        Assert.True(journal.IsBalanced);
        journal.Finalize(fy, period);
        
        Assert.Equal(JournalEntryStatus.Finalized, journal.Status);
    }
    
    [Fact]
    public void ContraAccount_BehavesNormallyForJournals()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test");
        
        string uniqueCode = Guid.NewGuid().ToString("N").Substring(0, 8);
        var group = org.AddRootAccountGroup($"G3_{uniqueCode}", "Contra Group", null, AccountType.Asset);
        // Contra account setup (AccountType = Asset, but Nature = Contra -> NormalBalance = Credit)
        var contraAccount = org.AddLedgerAccount(group, $"A3_{uniqueCode}", "Accumulated Depr", null, false, true, AccountNature.Contra);
        var expenseAccount = GetDirectPostingAccount(org, AccountType.Expense);

        journal.AddDebitLine(expenseAccount, 500m, "Depr Expense");
        journal.AddCreditLine(contraAccount, 500m, "Accumulated Depr");
        
        Assert.True(journal.IsBalanced);
        journal.Finalize(fy, period);
        
        Assert.Equal(JournalEntryStatus.Finalized, journal.Status);
    }

    [Fact]
    public void PostedJournal_Mutations_ThrowDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test Journal");

        var group = org.AddRootAccountGroup("G99", "Group 99", null, AccountType.Expense);
        var account1 = org.AddLedgerAccount(group, "A99_1", "Account 1", null, false, true);
        var account2 = org.AddLedgerAccount(group, "A99_2", "Account 2", null, false, true);

        journal.AddDebitLine(account1, 100m, "Debit");
        journal.AddCreditLine(account2, 100m, "Credit");

        journal.Finalize(fy, period);
        
        // Use reflection to set to Posted since MarkPosted is internal
        var method = typeof(JournalEntry).GetMethod("MarkPosted", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        method!.Invoke(journal, new object[] { "user", DateTimeOffset.UtcNow });

        Assert.Equal(JournalEntryStatus.Posted, journal.Status);

        Assert.Throws<DomainException>(() => { journal.AddDebitLine(account1, 50m, "D"); });
        Assert.Throws<DomainException>(() => { journal.AddCreditLine(account2, 50m, "C"); });
        Assert.Throws<DomainException>(() => { journal.RemoveLine(journal.Lines.First().Id); });
        Assert.Throws<DomainException>(() => { journal.Finalize(fy, period); });
    }

    [Fact]
    public void ReversedJournalEntry_Mutations_ThrowDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var voucher = GetApprovedVoucher(org, fy, period);
        var journal = JournalEntry.CreateFromVoucher(voucher, "Test Journal");

        var group = org.AddRootAccountGroup("G99", "Group 99", null, AccountType.Expense);
        var account1 = org.AddLedgerAccount(group, "A99_1", "Account 1", null, false, true);
        var account2 = org.AddLedgerAccount(group, "A99_2", "Account 2", null, false, true);

        journal.AddDebitLine(account1, 100m, "Debit");
        journal.AddCreditLine(account2, 100m, "Credit");

        journal.Finalize(fy, period);
        
        var methodPost = typeof(JournalEntry).GetMethod("MarkPosted", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        methodPost!.Invoke(journal, new object[] { "user", DateTimeOffset.UtcNow });

        var methodRev = typeof(JournalEntry).GetMethod("MarkReversed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        methodRev!.Invoke(journal, new object[] { Guid.NewGuid(), "user", DateTimeOffset.UtcNow });

        Assert.Equal(JournalEntryStatus.Reversed, journal.Status);

        Assert.Throws<DomainException>(() => { journal.AddDebitLine(account1, 50m, "D"); });
        Assert.Throws<DomainException>(() => { journal.AddCreditLine(account2, 50m, "C"); });
        Assert.Throws<DomainException>(() => { journal.RemoveLine(journal.Lines.First().Id); });
        Assert.Throws<DomainException>(() => { journal.Finalize(fy, period); });
    }
}
