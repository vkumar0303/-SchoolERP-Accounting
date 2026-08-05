using System;
using Xunit;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Tests.Accounting;

public class OrganizationTests
{
    [Fact]
    public void Constructor_ValidInputs_CreatesOrganization()
    {
        var org = new Organization("Main School");
        
        Assert.Equal("Main School", org.Name);
        Assert.Equal("INR", org.BaseCurrency);
        Assert.Equal(4, org.FiscalYearStartMonth);
        Assert.NotEqual(Guid.Empty, org.Id);
        Assert.True(org.CreatedAt <= DateTimeOffset.UtcNow);
        Assert.Empty(org.Branches);
        Assert.Empty(org.FinancialYears);
    }

    [Fact]
    public void Constructor_BlankName_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => new Organization("   "));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void Constructor_InvalidFiscalMonth_ThrowsDomainException(int month)
    {
        Assert.Throws<DomainException>(() => new Organization("Test", "INR", month));
    }

    [Fact]
    public void AddBranch_ValidInput_CreatesBranchAndAddsToCollection()
    {
        var org = new Organization("Main School");
        var branch = org.AddBranch("North Branch", "NB01");

        Assert.Equal(org.Id, branch.OrganizationId);
        Assert.Equal("North Branch", branch.Name);
        Assert.Equal("NB01", branch.Code);
        Assert.Single(org.Branches);
        Assert.Contains(branch, org.Branches);
    }

    [Fact]
    public void AddBranch_DuplicateCode_ThrowsDomainException()
    {
        var org = new Organization("Main School");
        org.AddBranch("Branch 1", "B01");
        
        Assert.Throws<DomainException>(() => org.AddBranch("Branch 2", "B01"));
    }

    [Fact]
    public void AddBranch_DuplicateCodeDifferentCasing_ThrowsDomainException()
    {
        var org = new Organization("Main School");
        org.AddBranch("Branch 1", "B01");
        
        Assert.Throws<DomainException>(() => org.AddBranch("Branch 2", "b01"));
    }

    [Fact]
    public void AddFinancialYear_ValidInput_CreatesFinancialYearAndAddsToCollection()
    {
        var org = new Organization("Main School");
        var start = new DateOnly(2024, 4, 1);
        var end = new DateOnly(2025, 3, 31);
        var fy = org.AddFinancialYear("2024-25", start, end);

        Assert.Equal(org.Id, fy.OrganizationId);
        Assert.Equal("2024-25", fy.Name);
        Assert.Equal(start, fy.StartDate);
        Assert.Equal(end, fy.EndDate);
        Assert.Single(org.FinancialYears);
        Assert.Contains(fy, org.FinancialYears);
    }

    [Fact]
    public void AddFinancialYear_Overlapping_ThrowsDomainException()
    {
        var org = new Organization("Main School");
        org.AddFinancialYear("FY1", new DateOnly(2024, 4, 1), new DateOnly(2025, 3, 31));
        
        Assert.Throws<DomainException>(() => org.AddFinancialYear("FY2", new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31)));
    }

    [Fact]
    public void AddFinancialYear_Adjacent_Succeeds()
    {
        var org = new Organization("Main School");
        org.AddFinancialYear("FY1", new DateOnly(2024, 4, 1), new DateOnly(2025, 3, 31));
        var fy2 = org.AddFinancialYear("FY2", new DateOnly(2025, 4, 1), new DateOnly(2026, 3, 31));
        
        Assert.Equal(2, org.FinancialYears.Count);
    }
}
