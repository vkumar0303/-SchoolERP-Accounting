using System;

namespace SchoolERP.Application.Queries.Accounting.Ledger;

public record AccountingBalanceDto
{
    public decimal Amount { get; init; }
    public AccountingBalanceSide Side { get; init; }

    public AccountingBalanceDto(decimal amount, AccountingBalanceSide side)
    {
        if (amount < 0)
            throw new ArgumentException("Amount must be non-negative.", nameof(amount));

        Amount = amount;
        Side = side;
    }
}
