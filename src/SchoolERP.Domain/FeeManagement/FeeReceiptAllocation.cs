using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FeeReceiptAllocation : Entity
{
    public Guid FeeReceiptId { get; private set; }
    public Guid FeeDemandId { get; private set; }
    public decimal AllocatedAmount { get; private set; }

    protected FeeReceiptAllocation() { }

    internal FeeReceiptAllocation(Guid feeReceiptId, Guid feeDemandId, decimal allocatedAmount)
    {
        if (feeReceiptId == Guid.Empty) throw new DomainException("FeeReceiptId cannot be empty.");
        if (feeDemandId == Guid.Empty) throw new DomainException("FeeDemandId cannot be empty.");
        if (allocatedAmount <= 0) throw new DomainException("Allocated amount must be greater than zero.");

        FeeReceiptId = feeReceiptId;
        FeeDemandId = feeDemandId;
        AllocatedAmount = allocatedAmount;
    }
}
