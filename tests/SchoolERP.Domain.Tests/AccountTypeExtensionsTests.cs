using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Domain.Tests;

public class AccountTypeExtensionsTests
{
    [Theory]
    [InlineData(AccountType.Asset, AccountNature.Standard, NormalBalance.Debit)]
    [InlineData(AccountType.Asset, AccountNature.Contra, NormalBalance.Credit)]
    [InlineData(AccountType.Liability, AccountNature.Standard, NormalBalance.Credit)]
    [InlineData(AccountType.Liability, AccountNature.Contra, NormalBalance.Debit)]
    [InlineData(AccountType.Equity, AccountNature.Standard, NormalBalance.Credit)]
    [InlineData(AccountType.Equity, AccountNature.Contra, NormalBalance.Debit)]
    [InlineData(AccountType.Income, AccountNature.Standard, NormalBalance.Credit)]
    [InlineData(AccountType.Income, AccountNature.Contra, NormalBalance.Debit)]
    [InlineData(AccountType.Expense, AccountNature.Standard, NormalBalance.Debit)]
    [InlineData(AccountType.Expense, AccountNature.Contra, NormalBalance.Credit)]
    public void GetNormalBalance_ReturnsExpectedMatrix(AccountType accountType, AccountNature nature, NormalBalance expectedBalance)
    {
        var actualBalance = accountType.GetNormalBalance(nature);
        Assert.Equal(expectedBalance, actualBalance);
    }
}
