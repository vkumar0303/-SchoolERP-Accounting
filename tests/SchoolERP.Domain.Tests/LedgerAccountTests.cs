using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using System;
using Xunit;

namespace SchoolERP.Domain.Tests;

public class LedgerAccountTests
{
    private Organization GetOrg() => new Organization("Test Org");

    [Fact]
    public void AddLedgerAccount_ValidNormalAccount_CreatesAccount()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("1000", "Expenses", null, AccountType.Expense);
        
        var ledger = org.AddLedgerAccount(group, "1001", "Electricity", null, isControlAccount: false, allowDirectPosting: true);

        Assert.Equal(org.Id, ledger.OrganizationId);
        Assert.Equal(group.Id, ledger.AccountGroupId);
        Assert.Equal("1001", ledger.AccountCode);
        Assert.Equal("Electricity", ledger.Name);
        Assert.Equal(AccountType.Expense, ledger.AccountType);
        Assert.Equal(NormalBalance.Debit, ledger.NormalBalance);
        Assert.False(ledger.IsControlAccount);
        Assert.True(ledger.AllowDirectPosting);
        Assert.True(ledger.IsActive);
        Assert.Single(org.LedgerAccounts);
    }

    [Fact]
    public void AddLedgerAccount_ValidControlAccount_CreatesAccount()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        
        var ledger = org.AddLedgerAccount(group, "1002", "AR Control", null, isControlAccount: true, allowDirectPosting: false);

        Assert.True(ledger.IsControlAccount);
        Assert.False(ledger.AllowDirectPosting);
    }

    [Fact]
    public void AddLedgerAccount_ControlAccountWithDirectPosting_ThrowsDomainException()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        
        Assert.Throws<DomainException>(() => 
            org.AddLedgerAccount(group, "1002", "AR Control", null, isControlAccount: true, allowDirectPosting: true));
    }

    [Fact]
    public void AddLedgerAccount_BlankCode_ThrowsDomainException()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        
        Assert.Throws<DomainException>(() => 
            org.AddLedgerAccount(group, "   ", "Name", null, false, true));
    }

    [Fact]
    public void AddLedgerAccount_DuplicateCode_ThrowsDomainException()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        org.AddLedgerAccount(group, "1001", "Account 1", null, false, true);
        
        Assert.Throws<DomainException>(() => 
            org.AddLedgerAccount(group, "1001", "Account 2", null, false, true));
    }

    [Fact]
    public void AddLedgerAccount_DuplicateCodeDifferentCasing_ThrowsDomainException()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        org.AddLedgerAccount(group, "1001-A", "Account 1", null, false, true);
        
        Assert.Throws<DomainException>(() => 
            org.AddLedgerAccount(group, "1001-a", "Account 2", null, false, true));
    }

    [Fact]
    public void AddLedgerAccount_DifferentOrgGroup_ThrowsDomainException()
    {
        var org1 = GetOrg();
        var org2 = GetOrg();
        var group = org1.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        
        Assert.Throws<DomainException>(() => 
            org2.AddLedgerAccount(group, "1001", "Account", null, false, true));
    }

    [Fact]
    public void DeactivateActivate_WorksAsExpected()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var ledger = org.AddLedgerAccount(group, "1001", "Account", null, false, true);
        
        ledger.Deactivate();
        Assert.False(ledger.IsActive);
        
        ledger.Activate();
        Assert.True(ledger.IsActive);
    }

    [Fact]
    public void AddLedgerAccount_InactiveGroup_ThrowsDomainException()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var ledger1 = org.AddLedgerAccount(group, "1001", "Account 1", null, false, true);
        
        group.Deactivate();
        
        // Assert attempting to add another ledger throws
        Assert.Throws<DomainException>(() => org.AddLedgerAccount(group, "1002", "Account 2", null, false, true));
        
        // Assert existing ledger remains active
        Assert.True(ledger1.IsActive);
    }
}
