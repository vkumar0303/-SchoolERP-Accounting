using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class Voucher : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid? BranchId { get; private set; }
    public Guid FinancialYearId { get; private set; }
    public Guid AccountingPeriodId { get; private set; }
    public string VoucherNumber { get; private set; }
    public VoucherType VoucherType { get; private set; }
    public DateOnly VoucherDate { get; private set; }
    public string Narration { get; private set; }
    public string? ReferenceNumber { get; private set; }
    public VoucherStatus Status { get; private set; }
    
    public string CreatedBy { get; private set; }
    public string? SubmittedBy { get; private set; }
    public DateTimeOffset? SubmittedAt { get; private set; }
    public string? ApprovedBy { get; private set; }
    public DateTimeOffset? ApprovedAt { get; private set; }
    public string? RejectedBy { get; private set; }
    public DateTimeOffset? RejectedAt { get; private set; }
    public string? RejectionReason { get; private set; }
    public string? CancelledBy { get; private set; }
    public DateTimeOffset? CancelledAt { get; private set; }
    public string? CancellationReason { get; private set; }
    public DateTimeOffset? PostedAt { get; private set; }
    public string? PostedBy { get; private set; }
    public DateTimeOffset? ReversedAt { get; private set; }
    public string? ReversedBy { get; private set; }
    public Guid? ReversalOfVoucherId { get; private set; }
    public Guid? ReversedByVoucherId { get; private set; }
    public string? ReversalReason { get; private set; }

    protected Voucher() 
    { 
        VoucherNumber = null!; 
        Narration = null!; 
        CreatedBy = null!; 
    }

    public Voucher(Organization organization, FinancialYear financialYear, AccountingPeriod accountingPeriod, 
        string voucherNumber, VoucherType voucherType, DateOnly voucherDate, string narration, 
        string createdBy, Branch? branch = null, string? referenceNumber = null, Guid? reversalOfVoucherId = null)
    {
        if (organization == null) throw new ArgumentNullException(nameof(organization));
        if (financialYear == null) throw new ArgumentNullException(nameof(financialYear));
        if (accountingPeriod == null) throw new ArgumentNullException(nameof(accountingPeriod));
        
        if (branch != null && branch.OrganizationId != organization.Id)
            throw new DomainException("Branch must belong to the same Organization.");
            
        if (financialYear.OrganizationId != organization.Id)
            throw new DomainException("FinancialYear must belong to the same Organization.");
            
        if (accountingPeriod.FinancialYearId != financialYear.Id)
            throw new DomainException("AccountingPeriod must belong to the FinancialYear.");

        if (financialYear.Status != FinancialYearStatus.Open)
            throw new DomainException("Vouchers can only be created in an Open FinancialYear.");

        if (accountingPeriod.Status != AccountingPeriodStatus.Open)
            throw new DomainException("Vouchers can only be created in an Open AccountingPeriod.");

        if (voucherDate < financialYear.StartDate || voucherDate > financialYear.EndDate)
            throw new DomainException("VoucherDate must fall within the FinancialYear.");

        if (voucherDate < accountingPeriod.StartDate || voucherDate > accountingPeriod.EndDate)
            throw new DomainException("VoucherDate must fall within the AccountingPeriod.");

        if (string.IsNullOrWhiteSpace(voucherNumber))
            throw new DomainException("VoucherNumber cannot be blank.");

        if (string.IsNullOrWhiteSpace(createdBy))
            throw new DomainException("CreatedBy cannot be blank.");

        if (string.IsNullOrWhiteSpace(narration))
            throw new DomainException("Narration cannot be blank.");

        OrganizationId = organization.Id;
        FinancialYearId = financialYear.Id;
        AccountingPeriodId = accountingPeriod.Id;
        BranchId = branch?.Id;
        VoucherNumber = voucherNumber.Trim();
        VoucherType = voucherType;
        VoucherDate = voucherDate;
        Narration = narration.Trim();
        CreatedBy = createdBy.Trim();
        ReferenceNumber = referenceNumber?.Trim();
        ReversalOfVoucherId = reversalOfVoucherId;
        Status = VoucherStatus.Draft;
    }

    private Voucher(Guid organizationId, Guid financialYearId, Guid accountingPeriodId, Guid? branchId,
        string voucherNumber, VoucherType voucherType, DateOnly voucherDate, string narration, 
        string createdBy, string? referenceNumber, Guid reversalOfVoucherId)
    {
        OrganizationId = organizationId;
        FinancialYearId = financialYearId;
        AccountingPeriodId = accountingPeriodId;
        BranchId = branchId;
        VoucherNumber = voucherNumber.Trim();
        VoucherType = voucherType;
        VoucherDate = voucherDate;
        Narration = narration.Trim();
        CreatedBy = createdBy.Trim();
        ReferenceNumber = referenceNumber?.Trim();
        ReversalOfVoucherId = reversalOfVoucherId;
        Status = VoucherStatus.Draft;
    }

    public static Voucher CreateReversal(Voucher originalVoucher, FinancialYear targetFinancialYear, AccountingPeriod targetAccountingPeriod, string reversalVoucherNumber, DateOnly reversalDate, string narration, string createdBy)
    {
        var reversal = new Voucher(
            originalVoucher.OrganizationId,
            targetFinancialYear.Id,
            targetAccountingPeriod.Id,
            originalVoucher.BranchId,
            reversalVoucherNumber,
            VoucherType.Journal,
            reversalDate,
            narration,
            createdBy,
            originalVoucher.ReferenceNumber,
            originalVoucher.Id
        );
        
        return reversal;
    }

    public void UpdateNarration(string narration)
    {
        if (Status != VoucherStatus.Draft)
            throw new DomainException("Can only update narration when voucher is in Draft status.");

        if (string.IsNullOrWhiteSpace(narration))
            throw new DomainException("Narration cannot be blank.");

        Narration = narration.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void UpdateReferenceNumber(string? referenceNumber)
    {
        if (Status != VoucherStatus.Draft)
            throw new DomainException("Can only update reference number when voucher is in Draft status.");

        ReferenceNumber = referenceNumber?.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Submit(string userId)
    {
        if (Status != VoucherStatus.Draft)
            throw new DomainException("Only Draft vouchers can be submitted.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("User ID cannot be blank.");

        Status = VoucherStatus.Submitted;
        SubmittedBy = userId.Trim();
        SubmittedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Approve(string userId)
    {
        if (Status != VoucherStatus.Submitted)
            throw new DomainException("Only Submitted vouchers can be approved.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("User ID cannot be blank.");

        Status = VoucherStatus.Approved;
        ApprovedBy = userId.Trim();
        ApprovedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Reject(string userId, string reason)
    {
        if (Status != VoucherStatus.Submitted)
            throw new DomainException("Only Submitted vouchers can be rejected.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("User ID cannot be blank.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Rejection reason cannot be blank.");

        Status = VoucherStatus.Rejected;
        RejectedBy = userId.Trim();
        RejectedAt = DateTimeOffset.UtcNow;
        RejectionReason = reason.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void ReturnToDraft(string userId)
    {
        if (Status != VoucherStatus.Rejected)
            throw new DomainException("Only Rejected vouchers can be returned to Draft.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("User ID cannot be blank.");

        Status = VoucherStatus.Draft;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Cancel(string userId, string reason)
    {
        if (Status == VoucherStatus.Posted || Status == VoucherStatus.Reversed || Status == VoucherStatus.Cancelled)
            throw new DomainException($"Cannot cancel a voucher in {Status} status.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("User ID cannot be blank.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("Cancellation reason cannot be blank.");

        Status = VoucherStatus.Cancelled;
        CancelledBy = userId.Trim();
        CancelledAt = DateTimeOffset.UtcNow;
        CancellationReason = reason.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void MarkPosted(string userId, DateTimeOffset postedAt)
    {
        if (Status != VoucherStatus.Approved)
            throw new DomainException($"Cannot post a voucher in status '{Status}'. Voucher must be Approved.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("User ID cannot be blank.");

        Status = VoucherStatus.Posted;
        PostedBy = userId.Trim();
        PostedAt = postedAt;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void MarkReversed(Guid reversedByVoucherId, string reversedBy, DateTimeOffset reversedAt, string reason)
    {
        if (Status != VoucherStatus.Posted)
            throw new DomainException($"Cannot reverse a voucher in status '{Status}'. Voucher must be Posted.");

        if (string.IsNullOrWhiteSpace(reversedBy))
            throw new DomainException("ReversedBy user ID cannot be blank.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new DomainException("ReversalReason cannot be blank.");

        Status = VoucherStatus.Reversed;
        ReversedByVoucherId = reversedByVoucherId;
        ReversedBy = reversedBy.Trim();
        ReversedAt = reversedAt;
        ReversalReason = reason.Trim();
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
