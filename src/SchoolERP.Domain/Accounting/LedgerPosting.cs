using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class LedgerPosting : Entity
{
    public Guid JournalEntryId { get; private set; }
    public Guid AccountId { get; private set; }
    
    // Signed amount: Positive for Debit, Negative for Credit
    public decimal Amount { get; private set; }
    
    public DateTimeOffset PostingDate { get; private set; }

    private LedgerPosting() { }

    private LedgerPosting(Guid journalEntryId, Guid accountId, decimal amount, DateTimeOffset postingDate)
    {
        if (journalEntryId == Guid.Empty)
            throw new DomainException("JournalEntryId is required.");
        if (accountId == Guid.Empty)
            throw new DomainException("AccountId is required.");
        if (amount == 0)
            throw new DomainException("Ledger posting amount cannot be zero.");

        Id = Guid.NewGuid();
        JournalEntryId = journalEntryId;
        AccountId = accountId;
        Amount = amount;
        PostingDate = postingDate;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public static LedgerPosting Create(Guid journalEntryId, Guid accountId, decimal amount, DateTimeOffset postingDate)
    {
        return new LedgerPosting(journalEntryId, accountId, amount, postingDate);
    }
}
