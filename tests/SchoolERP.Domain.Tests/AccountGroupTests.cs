using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using System;
using Xunit;

namespace SchoolERP.Domain.Tests;

public class AccountGroupTests
{
    private Organization GetOrg() => new Organization("Test Org");

    [Fact]
    public void AddRootAccountGroup_ValidInput_CreatesGroup()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("ASSET", "Assets", "All assets", AccountType.Asset);

        Assert.Equal(org.Id, group.OrganizationId);
        Assert.Null(group.ParentGroupId);
        Assert.Equal("ASSET", group.Code);
        Assert.Equal("Assets", group.Name);
        Assert.Equal(AccountType.Asset, group.AccountType);
        Assert.Equal(NormalBalance.Debit, group.NormalBalance);
        Assert.True(group.IsActive);
        Assert.Single(org.AccountGroups);
    }

    [Fact]
    public void AddChildAccountGroup_ValidInput_CreatesChildGroup()
    {
        var org = GetOrg();
        var parent = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var child = org.AddChildAccountGroup(parent, "1100", "Current Assets", null);

        Assert.Equal(org.Id, child.OrganizationId);
        Assert.Equal(parent.Id, child.ParentGroupId);
        Assert.Equal(AccountType.Asset, child.AccountType);
        Assert.Equal(2, org.AccountGroups.Count);
    }

    [Fact]
    public void AddRootAccountGroup_BlankCode_ThrowsDomainException()
    {
        var org = GetOrg();
        Assert.Throws<DomainException>(() => org.AddRootAccountGroup("", "Assets", null, AccountType.Asset));
    }

    [Fact]
    public void AddRootAccountGroup_BlankName_ThrowsDomainException()
    {
        var org = GetOrg();
        Assert.Throws<DomainException>(() => org.AddRootAccountGroup("1000", "   ", null, AccountType.Asset));
    }

    [Fact]
    public void AddRootAccountGroup_DuplicateCode_ThrowsDomainException()
    {
        var org = GetOrg();
        org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        
        Assert.Throws<DomainException>(() => org.AddRootAccountGroup("1000", "Other Assets", null, AccountType.Asset));
    }

    [Fact]
    public void AddChildAccountGroup_DuplicateCodeDifferentCasing_ThrowsDomainException()
    {
        var org = GetOrg();
        var parent = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        
        Assert.Throws<DomainException>(() => org.AddChildAccountGroup(parent, "1000", "Child", null));
    }

    [Fact]
    public void AddChildAccountGroup_DifferentOrg_ThrowsDomainException()
    {
        var org1 = GetOrg();
        var org2 = GetOrg();
        var parent = org1.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        
        Assert.Throws<DomainException>(() => org2.AddChildAccountGroup(parent, "1100", "Child", null));
    }

    [Fact]
    public void DeactivateActivate_WorksAsExpected()
    {
        var org = GetOrg();
        var group = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        
        group.Deactivate();
        Assert.False(group.IsActive);
        
        group.Activate();
        Assert.True(group.IsActive);
    }

    [Fact]
    public void MultipleOrgs_CanHaveSameCode()
    {
        var org1 = GetOrg();
        var org2 = GetOrg();
        
        org1.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        org2.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        
        Assert.Single(org1.AccountGroups);
        Assert.Single(org2.AccountGroups);
    }

    [Fact]
    public void AddChildAccountGroup_InactiveParent_ThrowsDomainException()
    {
        var org = GetOrg();
        var parent = org.AddRootAccountGroup("1000", "Assets", null, AccountType.Asset);
        var child1 = org.AddChildAccountGroup(parent, "1100", "Current Assets", null);
        
        parent.Deactivate();
        
        // Assert attempting to add another child throws
        Assert.Throws<DomainException>(() => org.AddChildAccountGroup(parent, "1200", "Student Receivables", null));
        
        // Assert existing child remains active
        Assert.True(child1.IsActive);
    }
}
