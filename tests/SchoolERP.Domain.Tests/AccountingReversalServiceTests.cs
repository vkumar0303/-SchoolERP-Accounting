using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Tests;

public class AccountingReversalServiceTests
{
    private (Organization org, FinancialYear fy, AccountingPeriod period, Voucher voucher, JournalEntry journal, LedgerAccount debitAccount, LedgerAccount creditAccount, AccountingPostingService postingService) SetupPostedJournal()
    {
        var org = new Organization("Test Org", "USD", 4);
        var fy = org.AddFinancialYear("2024-25", new DateOnly(2024, 4, 1), new DateOnly(2025, 3, 31));
        var period = fy.AddPeriod("April 2024", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        
        var group = org.AddRootAccountGroup("ASSET", "Assets", null, AccountType.Asset);
        var expenseGroup = org.AddRootAccountGroup("EXPENSE", "Expenses", null, AccountType.Expense);
        
        var debitAccount = org.AddLedgerAccount(expenseGroup, "E1", "Electricity Expense", null, false, true);
        var creditAccount = org.AddLedgerAccount(group, "A1", "Cash", null, false, true);

        var voucher = new Voucher(org, fy, period, "V1", VoucherType.Payment, new DateOnly(2024, 4, 15), "Paid electric bill", "user1");
        voucher.Submit("user1");
        voucher.Approve("user2");

        var journal = JournalEntry.CreateFromVoucher(voucher, "Journal description");
        journal.AddDebitLine(debitAccount, 10000m, "Electric bill");
        journal.AddCreditLine(creditAccount, 10000m, "Paid via cash");
        journal.Finalize(fy, period);

        var postingService = new AccountingPostingService();
        postingService.Post(voucher, journal, fy, period, new[] { debitAccount, creditAccount }, "user3");

        return (org, fy, period, voucher, journal, debitAccount, creditAccount, postingService);
    }

    [Fact]
    public void Reverse_SuccessfulReversal_CreatesExactOppositeAndUpdatesStatus()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        var service = new AccountingReversalService();
        var (reversalVoucher, reversalJournal) = service.Reverse(
            voucher, journal, fy, period, new[] { debitAccount, creditAccount },
            "REV-01", new DateOnly(2024, 4, 16), "admin", "Wrong account");

        // Verify status
        Assert.Equal(VoucherStatus.Reversed, voucher.Status);
        Assert.Equal(JournalEntryStatus.Reversed, journal.Status);
        Assert.Equal(VoucherStatus.Posted, reversalVoucher.Status);
        Assert.Equal(JournalEntryStatus.Posted, reversalJournal.Status);

        // Verify exact opposite lines
        var debitLine = reversalJournal.Lines.Single(l => l.LedgerAccountId == debitAccount.Id);
        var creditLine = reversalJournal.Lines.Single(l => l.LedgerAccountId == creditAccount.Id);
        
        Assert.Equal(0m, debitLine.DebitAmount);
        Assert.Equal(10000m, debitLine.CreditAmount);
        
        Assert.Equal(10000m, creditLine.DebitAmount);
        Assert.Equal(0m, creditLine.CreditAmount);

        // Verify relationships
        Assert.Equal(voucher.Id, reversalVoucher.ReversalOfVoucherId);
        Assert.Equal(reversalVoucher.Id, voucher.ReversedByVoucherId);
        Assert.Equal(journal.Id, reversalJournal.ReversalOfJournalEntryId);
        Assert.Equal(reversalJournal.Id, journal.ReversedByJournalEntryId);

        // Verify Audit metadata
        Assert.Equal("admin", voucher.ReversedBy);
        Assert.Equal("Wrong account", voucher.ReversalReason);
        Assert.NotNull(voucher.ReversedAt);
        Assert.Equal(voucher.ReversedAt, journal.ReversedAt);
        Assert.Equal("admin", journal.ReversedBy);
        
        Assert.Equal(VoucherType.Journal, reversalVoucher.VoucherType);
        Assert.Equal($"Reversal of {voucher.VoucherNumber}: Wrong account", reversalVoucher.Narration);
    }

    [Fact]
    public void Reverse_MultiLineReversal_PreservesExactAmountsAndLines()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2024-25", new DateOnly(2024, 4, 1), new DateOnly(2025, 3, 31));
        var period = fy.AddPeriod("April", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        
        var groupAsset = org.AddRootAccountGroup("ASSET", "Assets", null, AccountType.Asset);
        var groupExpense = org.AddRootAccountGroup("EXPENSE", "Expenses", null, AccountType.Expense);
        
        var expA = org.AddLedgerAccount(groupExpense, "E1", "Expense A", null, false, true);
        var bankCharges = org.AddLedgerAccount(groupExpense, "E2", "Bank Charges", null, false, true);
        var bank = org.AddLedgerAccount(groupAsset, "A1", "Bank", null, false, true);

        var voucher = new Voucher(org, fy, period, "V1", VoucherType.Payment, new DateOnly(2024, 4, 15), "Multi", "user1");
        voucher.Submit("u1");
        voucher.Approve("u2");

        var journal = JournalEntry.CreateFromVoucher(voucher, "Desc");
        journal.AddDebitLine(expA, 19800m, "Desc1");
        journal.AddDebitLine(bankCharges, 200m, "Desc2");
        journal.AddCreditLine(bank, 20000m, "Desc3");
        journal.Finalize(fy, period);

        new AccountingPostingService().Post(voucher, journal, fy, period, new[] { expA, bankCharges, bank }, "admin");

        var service = new AccountingReversalService();
        var (_, reversalJournal) = service.Reverse(voucher, journal, fy, period, new[] { expA, bankCharges, bank },
            "REV-01", new DateOnly(2024, 4, 16), "user", "Reason");

        Assert.Equal(3, reversalJournal.Lines.Count);
        Assert.Equal(20000m, reversalJournal.TotalDebit);
        Assert.Equal(20000m, reversalJournal.TotalCredit);

        Assert.Equal(19800m, reversalJournal.Lines.Single(l => l.LedgerAccountId == expA.Id).CreditAmount);
        Assert.Equal(0m, reversalJournal.Lines.Single(l => l.LedgerAccountId == expA.Id).DebitAmount);
        
        Assert.Equal(200m, reversalJournal.Lines.Single(l => l.LedgerAccountId == bankCharges.Id).CreditAmount);
        Assert.Equal(0m, reversalJournal.Lines.Single(l => l.LedgerAccountId == bankCharges.Id).DebitAmount);
        
        Assert.Equal(20000m, reversalJournal.Lines.Single(l => l.LedgerAccountId == bank.Id).DebitAmount);
        Assert.Equal(0m, reversalJournal.Lines.Single(l => l.LedgerAccountId == bank.Id).CreditAmount);
    }

    [Fact]
    public void Reverse_OriginalImmutability_DoesNotModifyOriginalLines()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        var originalDebit = journal.Lines.Single(l => l.LedgerAccountId == debitAccount.Id).DebitAmount;
        var originalCredit = journal.Lines.Single(l => l.LedgerAccountId == creditAccount.Id).CreditAmount;

        new AccountingReversalService().Reverse(voucher, journal, fy, period, new[] { debitAccount, creditAccount },
            "R1", new DateOnly(2024, 4, 16), "u", "r");

        // Verify original unchanged
        Assert.Equal(originalDebit, journal.Lines.Single(l => l.LedgerAccountId == debitAccount.Id).DebitAmount);
        Assert.Equal(originalCredit, journal.Lines.Single(l => l.LedgerAccountId == creditAccount.Id).CreditAmount);
        Assert.Equal(2, journal.Lines.Count);
    }

    [Fact]
    public void Reverse_LockedOriginalPeriod_SucceedsIfTargetIsOpen()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        period.Lock(); // Original period locked

        var targetPeriod = fy.AddPeriod("May", new DateOnly(2024, 5, 1), new DateOnly(2024, 5, 31));

        var service = new AccountingReversalService();
        var (_, reversalJournal) = service.Reverse(voucher, journal, fy, targetPeriod, new[] { debitAccount, creditAccount },
            "R1", new DateOnly(2024, 5, 2), "u", "r");

        Assert.Equal(JournalEntryStatus.Posted, reversalJournal.Status);
    }

    [Fact]
    public void Reverse_LockedTargetPeriod_ThrowsException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        var targetPeriod = fy.AddPeriod("May", new DateOnly(2024, 5, 1), new DateOnly(2024, 5, 31));
        targetPeriod.Lock();

        var service = new AccountingReversalService();
        
        var ex = Assert.Throws<DomainException>(() => service.Reverse(voucher, journal, fy, targetPeriod, new[] { debitAccount, creditAccount },
            "R1", new DateOnly(2024, 5, 2), "u", "r"));
        
        Assert.Contains("Target AccountingPeriod must be Open", ex.Message);
        Assert.Equal(VoucherStatus.Posted, voucher.Status);
    }

    [Fact]
    public void Reverse_ClosedTargetYear_ThrowsException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        period.Lock();
        period.Close();
        fy.BeginClosing();
        fy.Close();

        var service = new AccountingReversalService();
        
        var ex = Assert.Throws<DomainException>(() => service.Reverse(voucher, journal, fy, period, new[] { debitAccount, creditAccount },
            "R1", new DateOnly(2024, 4, 16), "u", "r"));
        
        Assert.Contains("Target FinancialYear must be Open", ex.Message);
    }

    [Fact]
    public void Reverse_InactiveLedger_Succeeds()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        debitAccount.Deactivate(); // Now inactive, but was used in original

        var service = new AccountingReversalService();
        var (_, reversalJournal) = service.Reverse(voucher, journal, fy, period, new[] { debitAccount, creditAccount },
            "R1", new DateOnly(2024, 4, 16), "u", "r");
            
        Assert.Equal(JournalEntryStatus.Posted, reversalJournal.Status);
    }

    [Fact]
    public void Reverse_MissingLedger_ThrowsException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        var service = new AccountingReversalService();
        
        var ex = Assert.Throws<DomainException>(() => service.Reverse(voucher, journal, fy, period, new[] { debitAccount }, // Missing creditAccount
            "R1", new DateOnly(2024, 4, 16), "u", "r"));
            
        Assert.Contains("was not supplied for reversal", ex.Message);
    }

    [Fact]
    public void Reverse_DuplicateLedgers_ThrowsException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        var service = new AccountingReversalService();
        
        var ex = Assert.Throws<DomainException>(() => service.Reverse(voucher, journal, fy, period, new[] { debitAccount, creditAccount, debitAccount }, 
            "R1", new DateOnly(2024, 4, 16), "u", "r"));
            
        Assert.Contains("Duplicate LedgerAccounts supplied", ex.Message);
    }

    [Fact]
    public void Reverse_DoubleReversal_ThrowsException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        var service = new AccountingReversalService();
        
        service.Reverse(voucher, journal, fy, period, new[] { debitAccount, creditAccount }, "R1", new DateOnly(2024, 4, 16), "u", "r");
        
        var ex = Assert.Throws<DomainException>(() => service.Reverse(voucher, journal, fy, period, new[] { debitAccount, creditAccount }, 
            "R2", new DateOnly(2024, 4, 17), "u", "r"));
            
        Assert.Contains("has already been reversed", ex.Message);
    }

    [Fact]
    public void Reverse_ReversingReversal_ThrowsException()
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        var service = new AccountingReversalService();
        
        var (revV, revJ) = service.Reverse(voucher, journal, fy, period, new[] { debitAccount, creditAccount }, "R1", new DateOnly(2024, 4, 16), "u", "r");
        
        var ex = Assert.Throws<DomainException>(() => service.Reverse(revV, revJ, fy, period, new[] { debitAccount, creditAccount }, 
            "R2", new DateOnly(2024, 4, 17), "u", "r"));
            
        Assert.Contains("Reversing a reversal transaction is not permitted", ex.Message);
    }

    [Theory]
    [InlineData("", "reason", "R1")]
    [InlineData("user", "", "R1")]
    [InlineData("user", "reason", "")]
    public void Reverse_BlankUserReasonNumber_ThrowsException(string user, string reason, string num)
    {
        var (org, fy, period, voucher, journal, debitAccount, creditAccount, _) = SetupPostedJournal();
        
        var service = new AccountingReversalService();
        
        Assert.Throws<DomainException>(() => service.Reverse(voucher, journal, fy, period, new[] { debitAccount, creditAccount }, 
            num, new DateOnly(2024, 4, 16), user, reason));
    }
}
