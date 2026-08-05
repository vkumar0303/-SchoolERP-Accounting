using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using System.Linq;
using Xunit;

namespace SchoolERP.Domain.Tests;

public class DefaultSchoolChartOfAccountsTests
{
    private Organization GetOrg() => new Organization("Test Org");

    [Fact]
    public void ApplyTo_CreatesExpectedRootGroups()
    {
        var org = GetOrg();
        DefaultSchoolChartOfAccounts.ApplyTo(org);

        var roots = org.AccountGroups.Where(g => g.ParentGroupId == null).ToList();
        
        Assert.Equal(5, roots.Count);
        Assert.Contains(roots, g => g.Code == "1000" && g.AccountType == AccountType.Asset);
        Assert.Contains(roots, g => g.Code == "2000" && g.AccountType == AccountType.Liability);
        Assert.Contains(roots, g => g.Code == "3000" && g.AccountType == AccountType.Equity);
        Assert.Contains(roots, g => g.Code == "4000" && g.AccountType == AccountType.Income);
        Assert.Contains(roots, g => g.Code == "5000" && g.AccountType == AccountType.Expense);
    }

    [Fact]
    public void ApplyTo_CreatesCriticalAccounts()
    {
        var org = GetOrg();
        DefaultSchoolChartOfAccounts.ApplyTo(org);

        var ledgers = org.LedgerAccounts.ToDictionary(l => l.AccountCode);

        Assert.True(ledgers.ContainsKey("1110")); // Cash in Hand
        Assert.True(ledgers.ContainsKey("1310")); // Academic Fee Receivable
        Assert.True(ledgers.ContainsKey("1320")); // Transport Fee Receivable
        Assert.True(ledgers.ContainsKey("1330")); // Hostel Fee Receivable
        Assert.True(ledgers.ContainsKey("2110")); // Vendor Payables
        Assert.True(ledgers.ContainsKey("2210")); // Salary Payable
        Assert.True(ledgers.ContainsKey("2510")); // Student Security Deposit Liability
        Assert.True(ledgers.ContainsKey("4110")); // Tuition Fee Income
        Assert.True(ledgers.ContainsKey("4170")); // Transport Fee Income
        Assert.True(ledgers.ContainsKey("5110")); // Salary Expense
        Assert.True(ledgers.ContainsKey("5210")); // Electricity Expense
        Assert.True(ledgers.ContainsKey("5510")); // Printing & Stationery Expense
        Assert.True(ledgers.ContainsKey("5810")); // Depreciation Expense
    }

    [Fact]
    public void ApplyTo_CorrectNormalBalances()
    {
        var org = GetOrg();
        DefaultSchoolChartOfAccounts.ApplyTo(org);

        var ledgers = org.LedgerAccounts.ToDictionary(l => l.AccountCode);

        Assert.Equal(NormalBalance.Debit, ledgers["1110"].NormalBalance); // Cash in Hand
        Assert.Equal(NormalBalance.Debit, ledgers["1310"].NormalBalance); // Academic Fee Receivable
        Assert.Equal(NormalBalance.Credit, ledgers["2110"].NormalBalance); // Vendor Payables
        Assert.Equal(NormalBalance.Credit, ledgers["2510"].NormalBalance); // Student Security Deposit Liability
        Assert.Equal(NormalBalance.Credit, ledgers["4110"].NormalBalance); // Tuition Fee Income
        Assert.Equal(NormalBalance.Debit, ledgers["5110"].NormalBalance); // Salary Expense
    }

    [Fact]
    public void ApplyTo_CorrectControlAccountSettings()
    {
        var org = GetOrg();
        DefaultSchoolChartOfAccounts.ApplyTo(org);

        var ledgers = org.LedgerAccounts.ToDictionary(l => l.AccountCode);

        // Control accounts (true, false)
        Assert.True(ledgers["1310"].IsControlAccount);
        Assert.False(ledgers["1310"].AllowDirectPosting);
        Assert.True(ledgers["1320"].IsControlAccount);
        Assert.False(ledgers["1320"].AllowDirectPosting);
        Assert.True(ledgers["2110"].IsControlAccount);
        Assert.False(ledgers["2110"].AllowDirectPosting);
        Assert.True(ledgers["2210"].IsControlAccount);
        Assert.False(ledgers["2210"].AllowDirectPosting);
        Assert.True(ledgers["2510"].IsControlAccount);
        Assert.False(ledgers["2510"].AllowDirectPosting);

        // Normal accounts (false, true)
        Assert.False(ledgers["1110"].IsControlAccount);
        Assert.True(ledgers["1110"].AllowDirectPosting);
        Assert.False(ledgers["4110"].IsControlAccount);
        Assert.True(ledgers["4110"].AllowDirectPosting);
        Assert.False(ledgers["5210"].IsControlAccount);
        Assert.True(ledgers["5210"].AllowDirectPosting);
    }

    [Fact]
    public void ApplyTo_CorrectHierarchy()
    {
        var org = GetOrg();
        DefaultSchoolChartOfAccounts.ApplyTo(org);

        var groups = org.AccountGroups.ToDictionary(g => g.Code);
        var ledgers = org.LedgerAccounts.ToDictionary(l => l.AccountCode);

        // Assets -> Student Receivables -> Academic Fee Receivable
        var assets = groups["1000"];
        var studRec = groups["1300"];
        var acadFee = ledgers["1310"];
        Assert.Null(assets.ParentGroupId);
        Assert.Equal(assets.Id, studRec.ParentGroupId);
        Assert.Equal(studRec.Id, acadFee.AccountGroupId);

        // Income -> Student Fee Income -> Tuition Fee Income
        var income = groups["4000"];
        var studFeeInc = groups["4100"];
        var tuitionFee = ledgers["4110"];
        Assert.Null(income.ParentGroupId);
        Assert.Equal(income.Id, studFeeInc.ParentGroupId);
        Assert.Equal(studFeeInc.Id, tuitionFee.AccountGroupId);

        // Expenses -> Utilities -> Electricity Expense
        var exp = groups["5000"];
        var util = groups["5200"];
        var elec = ledgers["5210"];
        Assert.Null(exp.ParentGroupId);
        Assert.Equal(exp.Id, util.ParentGroupId);
        Assert.Equal(util.Id, elec.AccountGroupId);
    }

    [Fact]
    public void ApplyTo_OrganizationIsolation_WorksIndependently()
    {
        var org1 = GetOrg();
        var org2 = GetOrg();

        DefaultSchoolChartOfAccounts.ApplyTo(org1);
        DefaultSchoolChartOfAccounts.ApplyTo(org2);

        Assert.Equal(35, org1.AccountGroups.Count);
        Assert.Equal(68, org1.LedgerAccounts.Count);

        Assert.Equal(35, org2.AccountGroups.Count);
        Assert.Equal(68, org2.LedgerAccounts.Count);

        // Entity IDs are unique
        var org1Assets = org1.AccountGroups.First(g => g.Code == "1000");
        var org2Assets = org2.AccountGroups.First(g => g.Code == "1000");

        Assert.NotEqual(org1Assets.Id, org2Assets.Id);
    }

    [Fact]
    public void ApplyTo_DuplicateApplication_ThrowsDomainException()
    {
        var org = GetOrg();
        DefaultSchoolChartOfAccounts.ApplyTo(org);

        Assert.Throws<DomainException>(() => DefaultSchoolChartOfAccounts.ApplyTo(org));

        // State remains the same (failed at the root group)
        Assert.Equal(35, org.AccountGroups.Count);
        Assert.Equal(68, org.LedgerAccounts.Count);
    }

    [Fact]
    public void ApplyTo_ExactCountTest()
    {
        var org = GetOrg();
        DefaultSchoolChartOfAccounts.ApplyTo(org);

        Assert.Equal(35, org.AccountGroups.Count);
        Assert.Equal(68, org.LedgerAccounts.Count);
    }

    [Fact]
    public void ApplyTo_CreatesAccumulatedDepreciation()
    {
        var org = GetOrg();
        DefaultSchoolChartOfAccounts.ApplyTo(org);

        var groups = org.AccountGroups.ToDictionary(g => g.Code);
        var ledgers = org.LedgerAccounts.ToDictionary(l => l.AccountCode);

        Assert.True(groups.ContainsKey("1900"));
        var accDepGroup = groups["1900"];
        Assert.Equal(AccountType.Asset, accDepGroup.AccountType);
        Assert.Equal(groups["1000"].Id, accDepGroup.ParentGroupId);

        var codes = new[] { "1910", "1920", "1930", "1940", "1950" };
        foreach (var code in codes)
        {
            var ledger = ledgers[code];
            Assert.Equal(AccountType.Asset, ledger.AccountType);
            Assert.Equal(AccountNature.Contra, ledger.AccountNature);
            Assert.Equal(NormalBalance.Credit, ledger.NormalBalance);
            Assert.True(ledger.AllowDirectPosting);
            Assert.False(ledger.IsControlAccount);
            Assert.Equal(accDepGroup.Id, ledger.AccountGroupId);
        }
    }
}
