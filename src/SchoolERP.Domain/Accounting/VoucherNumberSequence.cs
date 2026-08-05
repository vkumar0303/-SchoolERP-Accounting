using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class VoucherNumberSequence : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid FinancialYearId { get; private set; }
    public VoucherType VoucherType { get; private set; }
    public int LastNumber { get; private set; }

    public VoucherNumberSequence(Guid organizationId, Guid financialYearId, VoucherType voucherType)
    {
        if (organizationId == Guid.Empty)
            throw new DomainException("OrganizationId must not be empty.");

        if (financialYearId == Guid.Empty)
            throw new DomainException("FinancialYearId must not be empty.");

        OrganizationId = organizationId;
        FinancialYearId = financialYearId;
        VoucherType = voucherType;
        LastNumber = 0;
    }

    // Required by EF Core
    protected VoucherNumberSequence() { }

    public int AllocateNextNumber()
    {
        if (LastNumber >= 999999)
            throw new DomainException($"Voucher number sequence for {VoucherType} has reached the maximum allowed limit of 999999.");

        LastNumber++;
        UpdatedAt = DateTimeOffset.UtcNow;
        return LastNumber;
    }
}
