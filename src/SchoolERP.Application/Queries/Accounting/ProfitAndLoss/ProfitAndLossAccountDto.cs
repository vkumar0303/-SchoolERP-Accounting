using System;
using SchoolERP.Domain.Accounting;
using SchoolERP.Application.Queries.Accounting.Ledger;

namespace SchoolERP.Application.Queries.Accounting.ProfitAndLoss;

public record ProfitAndLossAccountDto
{
    public Guid LedgerAccountId { get; init; }
    public string AccountCode { get; init; } = string.Empty;
    public string AccountName { get; init; } = string.Empty;
    public AccountType AccountType { get; init; }
    public NormalBalance NormalBalance { get; init; }
    
    public decimal PeriodDebits { get; init; }
    public decimal PeriodCredits { get; init; }
    
    public decimal Contribution { get; init; }
    public AccountingBalanceDto Balance { get; init; } = null!;
    
    public bool IsAbnormalBalance => Balance.Side switch
    {
        AccountingBalanceSide.Zero => false,
        AccountingBalanceSide.Debit => NormalBalance != NormalBalance.Debit,
        AccountingBalanceSide.Credit => NormalBalance != NormalBalance.Credit,
        _ => false
    };
}
