using System;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Queries.Accounting.TrialBalance;

public record TrialBalanceData
{
    public Guid LedgerAccountId { get; init; }
    public string AccountCode { get; init; } = string.Empty;
    public string AccountName { get; init; } = string.Empty;
    public AccountType AccountType { get; init; }
    public NormalBalance NormalBalance { get; init; }
    
    public Guid? AccountGroupId { get; init; }
    public string? AccountGroupCode { get; init; }
    public string? AccountGroupName { get; init; }

    public decimal OpeningSigned { get; init; }
    public decimal PeriodDebits { get; init; }
    public decimal PeriodCredits { get; init; }
}
