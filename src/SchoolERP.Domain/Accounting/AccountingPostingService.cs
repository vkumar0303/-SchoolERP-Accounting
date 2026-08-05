using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class AccountingPostingService
{
    public void Post(
        Voucher voucher,
        JournalEntry journalEntry,
        FinancialYear financialYear,
        AccountingPeriod accountingPeriod,
        IEnumerable<LedgerAccount> ledgerAccounts,
        string userId)
    {
        if (voucher == null) throw new ArgumentNullException(nameof(voucher));
        if (journalEntry == null) throw new ArgumentNullException(nameof(journalEntry));
        if (financialYear == null) throw new ArgumentNullException(nameof(financialYear));
        if (accountingPeriod == null) throw new ArgumentNullException(nameof(accountingPeriod));
        if (ledgerAccounts == null) throw new DomainException("Ledger accounts must be supplied.");
        if (string.IsNullOrWhiteSpace(userId)) throw new DomainException("User ID cannot be blank.");

        var ledgerList = ledgerAccounts.ToList();
        var duplicates = ledgerList.GroupBy(l => l.Id).Where(g => g.Count() > 1).ToList();
        if (duplicates.Any())
            throw new DomainException("Duplicate ledger accounts supplied in the collection.");

        // Validate Voucher Status
        if (voucher.Status != VoucherStatus.Approved)
            throw new DomainException($"Cannot post a voucher in '{voucher.Status}' status. Must be Approved.");

        // Validate Journal Status
        if (journalEntry.Status != JournalEntryStatus.Finalized)
            throw new DomainException($"Cannot post a journal entry in '{journalEntry.Status}' status. Must be Finalized.");

        // Identity Matches
        if (journalEntry.VoucherId != voucher.Id)
            throw new DomainException("JournalEntry does not belong to the supplied Voucher.");

        if (journalEntry.OrganizationId != voucher.OrganizationId)
            throw new DomainException("JournalEntry OrganizationId does not match Voucher OrganizationId.");

        if (journalEntry.FinancialYearId != voucher.FinancialYearId)
            throw new DomainException("JournalEntry FinancialYearId does not match Voucher FinancialYearId.");

        if (journalEntry.AccountingPeriodId != voucher.AccountingPeriodId)
            throw new DomainException("JournalEntry AccountingPeriodId does not match Voucher AccountingPeriodId.");

        if (journalEntry.JournalDate != voucher.VoucherDate)
            throw new DomainException("JournalEntry JournalDate does not match Voucher VoucherDate.");

        // Validate FinancialYear
        if (financialYear.Id != voucher.FinancialYearId)
            throw new DomainException("Supplied FinancialYear does not match Voucher's FinancialYearId.");
            
        if (financialYear.OrganizationId != voucher.OrganizationId)
            throw new DomainException("FinancialYear does not belong to the Voucher's Organization.");

        if (financialYear.Status != FinancialYearStatus.Open)
            throw new DomainException($"Cannot post. FinancialYear is in '{financialYear.Status}' status. Must be Open.");

        // Validate AccountingPeriod
        if (accountingPeriod.Id != voucher.AccountingPeriodId)
            throw new DomainException("Supplied AccountingPeriod does not match Voucher's AccountingPeriodId.");

        if (accountingPeriod.FinancialYearId != financialYear.Id)
            throw new DomainException("AccountingPeriod does not belong to the supplied FinancialYear.");

        if (voucher.VoucherDate < accountingPeriod.StartDate || voucher.VoucherDate > accountingPeriod.EndDate)
            throw new DomainException("VoucherDate does not fall within the AccountingPeriod.");

        if (accountingPeriod.Status != AccountingPeriodStatus.Open)
            throw new DomainException($"Cannot post. AccountingPeriod is in '{accountingPeriod.Status}' status. Must be Open.");

        // Validate Journal Balance (Revalidation)
        if (journalEntry.Lines.Count < 2)
            throw new DomainException("JournalEntry must have at least 2 lines.");

        if (journalEntry.TotalDebit <= 0 || journalEntry.TotalCredit <= 0)
            throw new DomainException("JournalEntry must have positive total debit and credit amounts.");

        if (!journalEntry.IsBalanced)
            throw new DomainException("JournalEntry is not balanced (TotalDebit != TotalCredit).");

        // Validate Ledgers
        foreach (var line in journalEntry.Lines)
        {
            var ledger = ledgerList.FirstOrDefault(l => l.Id == line.LedgerAccountId);
            if (ledger == null)
                throw new DomainException($"LedgerAccount with ID '{line.LedgerAccountId}' was not supplied.");

            if (ledger.OrganizationId != voucher.OrganizationId)
                throw new DomainException($"LedgerAccount '{ledger.AccountCode}' does not belong to the same Organization.");

            if (!ledger.IsActive)
                throw new DomainException($"LedgerAccount '{ledger.AccountCode}' is inactive.");

            if (!ledger.AllowDirectPosting)
                throw new DomainException($"LedgerAccount '{ledger.AccountCode}' does not allow direct posting.");
        }

        // All Validations Passed, Atomic Mutation
        var postedAt = DateTimeOffset.UtcNow;
        voucher.MarkPosted(userId, postedAt);
        journalEntry.MarkPosted(userId, postedAt);
    }
}
