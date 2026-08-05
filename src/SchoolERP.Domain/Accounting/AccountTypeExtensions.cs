using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public static class AccountTypeExtensions
{
    public static NormalBalance GetNormalBalance(this AccountType accountType, AccountNature nature = AccountNature.Standard)
    {
        var standardBalance = accountType switch
        {
            AccountType.Asset => NormalBalance.Debit,
            AccountType.Expense => NormalBalance.Debit,
            AccountType.Liability => NormalBalance.Credit,
            AccountType.Equity => NormalBalance.Credit,
            AccountType.Income => NormalBalance.Credit,
            _ => throw new DomainException($"Unknown normal balance for account type {accountType}")
        };

        if (nature == AccountNature.Contra)
        {
            return standardBalance == NormalBalance.Debit ? NormalBalance.Credit : NormalBalance.Debit;
        }

        return standardBalance;
    }
}
