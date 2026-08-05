using System;

namespace SchoolERP.Application.Queries.Accounting.Ledger;

public record LedgerTransactionDto
{
    public DateOnly AccountingDate { get; init; }
    public string VoucherNumber { get; init; } = string.Empty;
    public string VoucherType { get; init; } = string.Empty;
    public string Particulars { get; init; } = string.Empty;
    
    public Guid JournalEntryId { get; init; }
    public Guid JournalEntryLineId { get; init; }
    
    public decimal DebitAmount { get; init; }
    public decimal CreditAmount { get; init; }
    
    public AccountingBalanceDto Balance { get; init; } = default!;
    
    public bool IsReversal { get; init; }
    public Guid? ReversalOfJournalEntryId { get; init; }
}
