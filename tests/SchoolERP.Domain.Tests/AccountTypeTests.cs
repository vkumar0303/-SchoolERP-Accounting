using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using System;
using Xunit;

namespace SchoolERP.Domain.Tests;

public class AccountTypeTests
{
    [Theory]
    [InlineData(AccountType.Asset, NormalBalance.Debit)]
    [InlineData(AccountType.Expense, NormalBalance.Debit)]
    [InlineData(AccountType.Liability, NormalBalance.Credit)]
    [InlineData(AccountType.Equity, NormalBalance.Credit)]
    [InlineData(AccountType.Income, NormalBalance.Credit)]
    public void GetNormalBalance_ReturnsCorrectBalance(AccountType type, NormalBalance expectedBalance)
    {
        Assert.Equal(expectedBalance, type.GetNormalBalance());
    }

    [Fact]
    public void GetNormalBalance_InvalidType_ThrowsDomainException()
    {
        var invalidType = (AccountType)999;
        Assert.Throws<DomainException>(() => invalidType.GetNormalBalance());
    }
}
