using System;
using System.Collections.Generic;

namespace SchoolERP.Domain.Finance;

public class AccountingPostingEntry
{
    public Guid LedgerAccountId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class AccountingPostingRequest
{
    public string SourceModule { get; } = "FeeSettlement";
    public string SourceReference { get; }
    public IReadOnlyCollection<AccountingPostingEntry> Entries { get; }

    public AccountingPostingRequest(string sourceReference, IEnumerable<AccountingPostingEntry> entries)
    {
        if (string.IsNullOrWhiteSpace(sourceReference))
            throw new ArgumentException("Source reference cannot be empty.", nameof(sourceReference));
            
        SourceReference = sourceReference;
        Entries = new List<AccountingPostingEntry>(entries).AsReadOnly();
    }
}
