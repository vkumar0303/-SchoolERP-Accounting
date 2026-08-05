using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Domain.Tests;

public class VoucherTests
{
    private Organization GetValidOrganization()
    {
        return new Organization("Test Org", "INR", 4);
    }

    private FinancialYear GetValidFinancialYear(Organization org)
    {
        return org.AddFinancialYear("2025-26", new DateOnly(2025, 4, 1), new DateOnly(2026, 3, 31));
    }

    private AccountingPeriod GetValidAccountingPeriod(FinancialYear fy)
    {
        return fy.AddPeriod("April 2025", new DateOnly(2025, 4, 1), new DateOnly(2025, 4, 30));
    }

    [Fact]
    public void Constructor_ValidInputs_CreatesVoucher()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var branch = org.AddBranch("Main Branch", "MB01");
        var date = new DateOnly(2025, 4, 15);

        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test receipt", "User1", branch, "Ref123");

        Assert.Equal(org.Id, voucher.OrganizationId);
        Assert.Equal(branch.Id, voucher.BranchId);
        Assert.Equal(fy.Id, voucher.FinancialYearId);
        Assert.Equal(period.Id, voucher.AccountingPeriodId);
        Assert.Equal("V001", voucher.VoucherNumber);
        Assert.Equal(VoucherType.Receipt, voucher.VoucherType);
        Assert.Equal(date, voucher.VoucherDate);
        Assert.Equal("Test receipt", voucher.Narration);
        Assert.Equal("User1", voucher.CreatedBy);
        Assert.Equal("Ref123", voucher.ReferenceNumber);
        Assert.Equal(VoucherStatus.Draft, voucher.Status);
    }

    [Fact]
    public void Constructor_DateBeforeFinancialYear_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 3, 31);

        Assert.Throws<DomainException>(() => new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1"));
    }

    [Fact]
    public void Constructor_DateOutsideAccountingPeriod_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy); // Apr 1 - Apr 30
        var date = new DateOnly(2025, 5, 1);

        Assert.Throws<DomainException>(() => new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1"));
    }

    [Fact]
    public void Constructor_DateOnBoundary_CreatesVoucher()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy); // Apr 1 - Apr 30
        
        var date1 = new DateOnly(2025, 4, 1);
        var date2 = new DateOnly(2025, 4, 30);

        var voucher1 = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date1, "Test", "User1");
        var voucher2 = new Voucher(org, fy, period, "V002", VoucherType.Receipt, date2, "Test", "User1");

        Assert.Equal(date1, voucher1.VoucherDate);
        Assert.Equal(date2, voucher2.VoucherDate);
    }

    [Fact]
    public void Constructor_ClosedFinancialYear_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        
        period.Lock();
        period.Close();
        fy.BeginClosing();
        fy.Close();
        
        var date = new DateOnly(2025, 4, 15);

        Assert.Throws<DomainException>(() => new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1"));
    }

    [Fact]
    public void Constructor_ClosingFinancialYear_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        
        fy.BeginClosing();
        var date = new DateOnly(2025, 4, 15);

        Assert.Throws<DomainException>(() => new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1"));
    }

    [Fact]
    public void Constructor_LockedPeriod_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        
        period.Lock();
        var date = new DateOnly(2025, 4, 15);

        Assert.Throws<DomainException>(() => new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1"));
    }

    [Fact]
    public void Constructor_ClosedPeriod_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        
        period.Lock();
        period.Close();
        var date = new DateOnly(2025, 4, 15);

        Assert.Throws<DomainException>(() => new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1"));
    }

    [Fact]
    public void Constructor_MismatchedOrganizationForBranch_ThrowsDomainException()
    {
        var org1 = GetValidOrganization();
        var org2 = GetValidOrganization();
        var fy = GetValidFinancialYear(org1);
        var period = GetValidAccountingPeriod(fy);
        var branch = org2.AddBranch("Other Branch", "OB01");
        var date = new DateOnly(2025, 4, 15);

        Assert.Throws<DomainException>(() => new Voucher(org1, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1", branch));
    }

    [Fact]
    public void Constructor_MismatchedOrganizationForFinancialYear_ThrowsDomainException()
    {
        var org1 = GetValidOrganization();
        var org2 = GetValidOrganization();
        var fy = GetValidFinancialYear(org2);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);

        Assert.Throws<DomainException>(() => new Voucher(org1, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1"));
    }

    [Fact]
    public void Constructor_MismatchedFinancialYearForPeriod_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy1 = GetValidFinancialYear(org);
        var fy2 = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        var period = fy2.AddPeriod("April 2026", new DateOnly(2026, 4, 1), new DateOnly(2026, 4, 30));
        var date = new DateOnly(2025, 4, 15);

        Assert.Throws<DomainException>(() => new Voucher(org, fy1, period, "V001", VoucherType.Receipt, date, "Test", "User1"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_InvalidVoucherNumber_ThrowsDomainException(string? invalidNumber)
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);

        Assert.Throws<DomainException>(() => new Voucher(org, fy, period, invalidNumber!, VoucherType.Receipt, date, "Test", "User1"));
    }

    [Fact]
    public void Submit_ValidDraft_UpdatesStatus()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        voucher.Submit("User2");

        Assert.Equal(VoucherStatus.Submitted, voucher.Status);
        Assert.Equal("User2", voucher.SubmittedBy);
        Assert.NotNull(voucher.SubmittedAt);
    }

    [Fact]
    public void Submit_AlreadySubmitted_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        voucher.Submit("User2");

        Assert.Throws<DomainException>(() => voucher.Submit("User3"));
    }

    [Fact]
    public void Approve_ValidSubmitted_UpdatesStatus()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        voucher.Submit("User2");
        voucher.Approve("User3");

        Assert.Equal(VoucherStatus.Approved, voucher.Status);
        Assert.Equal("User3", voucher.ApprovedBy);
        Assert.NotNull(voucher.ApprovedAt);
    }

    [Fact]
    public void Approve_DraftVoucher_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        Assert.Throws<DomainException>(() => voucher.Approve("User3"));
    }

    [Fact]
    public void Reject_ValidSubmitted_UpdatesStatus()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        voucher.Submit("User2");
        voucher.Reject("User3", "Invalid amount");

        Assert.Equal(VoucherStatus.Rejected, voucher.Status);
        Assert.Equal("User3", voucher.RejectedBy);
        Assert.Equal("Invalid amount", voucher.RejectionReason);
        Assert.NotNull(voucher.RejectedAt);
    }

    [Fact]
    public void ReturnToDraft_RejectedVoucher_UpdatesStatus()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        voucher.Submit("User2");
        voucher.Reject("User3", "Invalid amount");
        voucher.ReturnToDraft("User1");

        Assert.Equal(VoucherStatus.Draft, voucher.Status);
        // Previous metadata should still exist
        Assert.Equal("User3", voucher.RejectedBy);
        Assert.Equal("Invalid amount", voucher.RejectionReason);
    }

    [Theory]
    [InlineData(VoucherStatus.Draft)]
    [InlineData(VoucherStatus.Submitted)]
    [InlineData(VoucherStatus.Approved)]
    public void Cancel_ValidStatuses_UpdatesStatus(VoucherStatus statusToReach)
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        if (statusToReach == VoucherStatus.Submitted || statusToReach == VoucherStatus.Approved)
        {
            voucher.Submit("User2");
        }
        
        if (statusToReach == VoucherStatus.Approved)
        {
            voucher.Approve("User3");
        }

        voucher.Cancel("User4", "Wrong entry");

        Assert.Equal(VoucherStatus.Cancelled, voucher.Status);
        Assert.Equal("User4", voucher.CancelledBy);
        Assert.Equal("Wrong entry", voucher.CancellationReason);
        Assert.NotNull(voucher.CancelledAt);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        voucher.Cancel("User2", "Reason");

        Assert.Throws<DomainException>(() => voucher.Cancel("User3", "Another reason"));
    }

    [Fact]
    public void UpdateNarration_DraftVoucher_UpdatesNarration()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        voucher.UpdateNarration("New narration");

        Assert.Equal("New narration", voucher.Narration);
    }

    [Fact]
    public void UpdateNarration_SubmittedVoucher_ThrowsDomainException()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        voucher.Submit("User2");

        Assert.Throws<DomainException>(() => voucher.UpdateNarration("New narration"));
    }

    [Fact]
    public void UpdateReferenceNumber_DraftVoucher_UpdatesReferenceNumber()
    {
        var org = GetValidOrganization();
        var fy = GetValidFinancialYear(org);
        var period = GetValidAccountingPeriod(fy);
        var date = new DateOnly(2025, 4, 15);
        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Receipt, date, "Test", "User1");

        voucher.UpdateReferenceNumber("Ref456");

        Assert.Equal("Ref456", voucher.ReferenceNumber);
    }

    [Fact]
    public void VoucherTypes_ExistAsRequired()
    {
        // Testing that all required enum values are present
        var values = Enum.GetValues<VoucherType>();
        
        Assert.Contains(VoucherType.Receipt, values);
        Assert.Contains(VoucherType.Payment, values);
        Assert.Contains(VoucherType.Contra, values);
        Assert.Contains(VoucherType.Journal, values);
        Assert.Contains(VoucherType.Purchase, values);
        Assert.Contains(VoucherType.Income, values);
        Assert.Contains(VoucherType.DebitNote, values);
        Assert.Contains(VoucherType.CreditNote, values);
        Assert.Contains(VoucherType.OpeningBalance, values);
    }

    [Fact]
    public void PostedVoucher_Mutations_ThrowDomainException()
    {
        var org = new Organization("TESTORG", "Test Organization");
        var fy = org.AddFinancialYear("FY", new DateOnly(2023, 4, 1), new DateOnly(2024, 3, 31));
        var period = fy.AddPeriod("April 2023", new DateOnly(2023, 4, 1), new DateOnly(2023, 4, 30));

        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Journal, new DateOnly(2023, 4, 15), "Test", "user1");
        voucher.Submit("user1");
        voucher.Approve("user2");

        var method = typeof(Voucher).GetMethod("MarkPosted", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        method!.Invoke(voucher, new object[] { "user", DateTimeOffset.UtcNow });

        Assert.Equal(VoucherStatus.Posted, voucher.Status);

        Assert.Throws<DomainException>(() => voucher.UpdateNarration("New Narration"));
        Assert.Throws<DomainException>(() => voucher.UpdateReferenceNumber("REF123"));
        Assert.Throws<DomainException>(() => voucher.Submit("user1"));
        Assert.Throws<DomainException>(() => voucher.Approve("user2"));
        Assert.Throws<DomainException>(() => voucher.Reject("user3", "reason"));
        Assert.Throws<DomainException>(() => voucher.ReturnToDraft("user4"));
        Assert.Throws<DomainException>(() => voucher.Cancel("user5", "reason"));
    }

    [Fact]
    public void ReversedVoucher_Mutations_ThrowDomainException()
    {
        var org = new Organization("TESTORG", "Test Organization");
        var fy = org.AddFinancialYear("FY", new DateOnly(2023, 4, 1), new DateOnly(2024, 3, 31));
        var period = fy.AddPeriod("April 2023", new DateOnly(2023, 4, 1), new DateOnly(2023, 4, 30));

        var voucher = new Voucher(org, fy, period, "V001", VoucherType.Journal, new DateOnly(2023, 4, 15), "Test", "user1");
        voucher.Submit("user1");
        voucher.Approve("user2");

        var methodPost = typeof(Voucher).GetMethod("MarkPosted", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        methodPost!.Invoke(voucher, new object[] { "user", DateTimeOffset.UtcNow });

        var methodRev = typeof(Voucher).GetMethod("MarkReversed", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        methodRev!.Invoke(voucher, new object[] { Guid.NewGuid(), "user", DateTimeOffset.UtcNow, "reason" });

        Assert.Equal(VoucherStatus.Reversed, voucher.Status);

        Assert.Throws<DomainException>(() => voucher.UpdateNarration("New Narration"));
        Assert.Throws<DomainException>(() => voucher.UpdateReferenceNumber("REF123"));
        Assert.Throws<DomainException>(() => voucher.Submit("user1"));
        Assert.Throws<DomainException>(() => voucher.Approve("user2"));
        Assert.Throws<DomainException>(() => voucher.Reject("user3", "reason"));
        Assert.Throws<DomainException>(() => voucher.ReturnToDraft("user4"));
        Assert.Throws<DomainException>(() => voucher.Cancel("user5", "reason"));
    }
}
