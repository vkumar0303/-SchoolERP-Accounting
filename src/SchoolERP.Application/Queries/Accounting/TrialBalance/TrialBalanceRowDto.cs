using System;
using SchoolERP.Domain.Accounting;
using SchoolERP.Application.Queries.Accounting.Ledger;

namespace SchoolERP.Application.Queries.Accounting.TrialBalance;

public record TrialBalanceRowDto
{
    public Guid LedgerAccountId { get; init; }
    public string AccountCode { get; init; } = string.Empty;
    public string AccountName { get; init; } = string.Empty;
    public AccountType AccountType { get; init; }
    public NormalBalance NormalBalance { get; init; }
    
    public Guid? AccountGroupId { get; init; }
    public string? AccountGroupCode { get; init; }
    public string? AccountGroupName { get; init; }

    public AccountingBalanceDto OpeningBalance { get; init; } = null!;
    public decimal TotalDebits { get; init; }
    public decimal TotalCredits { get; init; }
    public AccountingBalanceDto ClosingBalance { get; init; } = null!;
}
