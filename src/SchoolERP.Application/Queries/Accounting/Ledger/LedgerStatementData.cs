using System;
using System.Collections.Generic;

namespace SchoolERP.Application.Queries.Accounting.Ledger;

public record LedgerStatementData
{
    public Guid LedgerAccountId { get; init; }
    public string AccountCode { get; init; } = string.Empty;
    public string AccountName { get; init; } = string.Empty;
    public string AccountType { get; init; } = string.Empty;
    public string NormalBalance { get; init; } = string.Empty;
    
    public decimal OpeningSignedBalance { get; init; }
    public decimal TotalDebits { get; init; }
    public decimal TotalCredits { get; init; }
    
    public List<LedgerTransactionData> Transactions { get; init; } = new();
}

public record LedgerTransactionData
{
    public DateOnly AccountingDate { get; init; }
    public string VoucherNumber { get; init; } = string.Empty;
    public string VoucherType { get; init; } = string.Empty;
    public string Particulars { get; init; } = string.Empty;
    
    public Guid JournalEntryId { get; init; }
    public Guid JournalEntryLineId { get; init; }
    
    public decimal DebitAmount { get; init; }
    public decimal CreditAmount { get; init; }
    
    public bool IsReversal { get; init; }
    public Guid? ReversalOfJournalEntryId { get; init; }
}
