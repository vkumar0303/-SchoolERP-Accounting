using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class AccountingReversalService
{
    public (Voucher ReversalVoucher, JournalEntry ReversalJournal) Reverse(
        Voucher originalVoucher,
        JournalEntry originalJournal,
        FinancialYear targetFinancialYear,
        AccountingPeriod targetAccountingPeriod,
        IEnumerable<LedgerAccount> ledgerAccounts,
        string reversalVoucherNumber,
        DateOnly reversalDate,
        string userId,
        string reason)
    {
        // 1. Validate arguments/nulls
        if (originalVoucher == null) throw new ArgumentNullException(nameof(originalVoucher));
        if (originalJournal == null) throw new ArgumentNullException(nameof(originalJournal));
        if (targetFinancialYear == null) throw new ArgumentNullException(nameof(targetFinancialYear));
        if (targetAccountingPeriod == null) throw new ArgumentNullException(nameof(targetAccountingPeriod));
        if (ledgerAccounts == null) throw new ArgumentNullException(nameof(ledgerAccounts));

        // 2. Validate user
        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("User ID cannot be blank.");
        userId = userId.Trim();

        // 3. Validate reason
        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Reversal reason cannot be blank.");
        reason = reason.Trim();

        // 4. Validate reversal VoucherNumber
        if (string.IsNullOrWhiteSpace(reversalVoucherNumber))
            throw new DomainException("Reversal VoucherNumber cannot be blank.");
        reversalVoucherNumber = reversalVoucherNumber.Trim();

        // 5. Validate duplicate-reversal state
        if (originalVoucher.ReversedByVoucherId != null || originalJournal.ReversedByJournalEntryId != null || originalVoucher.Status == VoucherStatus.Reversed || originalJournal.Status == JournalEntryStatus.Reversed)
            throw new DomainException("This transaction has already been reversed.");

        // 6. Validate original Voucher status
        if (originalVoucher.Status != VoucherStatus.Posted)
            throw new DomainException($"Cannot reverse a voucher in status '{originalVoucher.Status}'. Original voucher must be Posted.");

        // 7. Validate original Journal status
        if (originalJournal.Status != JournalEntryStatus.Posted)
            throw new DomainException($"Cannot reverse a journal entry in status '{originalJournal.Status}'. Original journal must be Posted.");

        // 8. Validate reversal-of-reversal restriction
        if (originalVoucher.ReversalOfVoucherId != null || originalJournal.ReversalOfJournalEntryId != null)
            throw new DomainException("Reversing a reversal transaction is not permitted.");

        // 9. Validate Voucher <-> Journal relationship
        if (originalJournal.VoucherId != originalVoucher.Id)
            throw new DomainException("Original JournalEntry does not belong to Original Voucher.");
        if (originalVoucher.OrganizationId != originalJournal.OrganizationId ||
            originalVoucher.FinancialYearId != originalJournal.FinancialYearId ||
            originalVoucher.AccountingPeriodId != originalJournal.AccountingPeriodId ||
            originalVoucher.VoucherDate != originalJournal.JournalDate)
            throw new DomainException("Original Voucher and JournalEntry identity fields do not match.");

        // 10. Validate original journal balance/line count
        if (originalJournal.Lines.Count < 2)
            throw new DomainException("Original JournalEntry has less than 2 lines.");
        if (originalJournal.TotalDebit <= 0 || originalJournal.TotalCredit <= 0)
            throw new DomainException("Original JournalEntry totals must be greater than zero.");
        if (originalJournal.TotalDebit != originalJournal.TotalCredit)
            throw new DomainException("Original JournalEntry is not balanced.");

        // 11. Validate target FinancialYear
        if (targetFinancialYear.OrganizationId != originalVoucher.OrganizationId)
            throw new DomainException("Target FinancialYear does not belong to the same Organization.");
        if (targetFinancialYear.Status != FinancialYearStatus.Open)
            throw new DomainException("Target FinancialYear must be Open.");
        if (reversalDate < targetFinancialYear.StartDate || reversalDate > targetFinancialYear.EndDate)
            throw new DomainException("ReversalDate must fall within the target FinancialYear.");

        // 12. Validate target AccountingPeriod
        if (targetAccountingPeriod.FinancialYearId != targetFinancialYear.Id)
            throw new DomainException("Target AccountingPeriod does not belong to target FinancialYear.");
        if (targetAccountingPeriod.Status != AccountingPeriodStatus.Open)
            throw new DomainException("Target AccountingPeriod must be Open.");
        if (reversalDate < targetAccountingPeriod.StartDate || reversalDate > targetAccountingPeriod.EndDate)
            throw new DomainException("ReversalDate must fall within the target AccountingPeriod.");

        // 13. Validate LedgerAccount collection
        var ledgerList = ledgerAccounts.ToList();
        var suppliedLedgerIds = ledgerList.Select(l => l.Id).ToList();

        // 14. Validate ledger uniqueness
        if (suppliedLedgerIds.Distinct().Count() != suppliedLedgerIds.Count)
            throw new DomainException("Duplicate LedgerAccounts supplied.");

        // 15. Validate complete ledger coverage & organization ownership
        foreach (var originalLine in originalJournal.Lines)
        {
            var matchedLedger = ledgerList.FirstOrDefault(l => l.Id == originalLine.LedgerAccountId);
            if (matchedLedger == null)
                throw new DomainException($"LedgerAccount with ID {originalLine.LedgerAccountId} was not supplied for reversal.");

            if (matchedLedger.OrganizationId != originalVoucher.OrganizationId)
                throw new DomainException("Supplied LedgerAccount does not belong to the correct Organization.");
        }

        // GENERATE REVERSAL

        var narration = $"Reversal of {originalVoucher.VoucherNumber}: {reason}";
        
        var reversalVoucher = Voucher.CreateReversal(
            originalVoucher, 
            targetFinancialYear, 
            targetAccountingPeriod, 
            reversalVoucherNumber, 
            reversalDate, 
            narration, 
            userId);

        reversalVoucher.Submit(userId);
        reversalVoucher.Approve(userId);

        var reversalJournal = JournalEntry.CreateReversal(reversalVoucher, originalJournal, narration);

        foreach (var originalLine in originalJournal.Lines)
        {
            var matchedLedger = ledgerList.First(l => l.Id == originalLine.LedgerAccountId);
            var lineDescription = $"Reversal: {originalLine.Description}";

            // Swap Debit and Credit exactly
            reversalJournal.AddReversalLine(matchedLedger, originalLine.CreditAmount, originalLine.DebitAmount, lineDescription);
        }

        reversalJournal.Finalize(targetFinancialYear, targetAccountingPeriod);

        var postedAt = DateTimeOffset.UtcNow;
        reversalVoucher.MarkPosted(userId, postedAt);
        reversalJournal.MarkPosted(userId, postedAt);

        originalVoucher.MarkReversed(reversalVoucher.Id, userId, postedAt, reason);
        originalJournal.MarkReversed(reversalJournal.Id, userId, postedAt);

        return (reversalVoucher, reversalJournal);
    }
}
