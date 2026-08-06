namespace SchoolERP.Application.Queries.Accounting.BalanceSheet;

using SchoolERP.Domain.Accounting;
using SchoolERP.Application.Queries.Accounting.Ledger;

public class BalanceSheetAccountDto
{
    public Guid AccountId { get; init; }
    public string AccountCode { get; init; } = string.Empty;
    public string AccountName { get; init; } = string.Empty;
    public AccountType AccountType { get; init; }
    public NormalBalance NormalBalance { get; init; }

    public AccountingBalanceDto Balance { get; init; } = null!;
    public decimal Contribution { get; init; }

    public bool IsAbnormalBalance => Balance.Side switch
    {
        AccountingBalanceSide.Zero => false,
        AccountingBalanceSide.Debit => NormalBalance != NormalBalance.Debit,
        AccountingBalanceSide.Credit => NormalBalance != NormalBalance.Credit,
        _ => false
    };
}
