namespace SchoolERP.Application.Queries.Accounting;

using System;
using SchoolERP.Application.Queries.Accounting.Ledger;

public static class AccountingBalanceHelper
{
    public static AccountingBalanceDto ConvertToBalanceDto(decimal signedAmount)
    {
        if (signedAmount > 0)
        {
            return new AccountingBalanceDto(signedAmount, AccountingBalanceSide.Debit);
        }
        else if (signedAmount < 0)
        {
            return new AccountingBalanceDto(Math.Abs(signedAmount), AccountingBalanceSide.Credit);
        }
        else
        {
            return new AccountingBalanceDto(0m, AccountingBalanceSide.Zero);
        }
    }
}
