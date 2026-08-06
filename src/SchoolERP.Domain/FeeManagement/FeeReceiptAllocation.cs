using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FeeReceiptAllocation : Entity
{
    public Guid FinancialSettlementId { get; private set; }
    public Guid FeeDemandId { get; private set; }
    public decimal AllocatedAmount { get; private set; }

    protected FeeReceiptAllocation() { }

    internal FeeReceiptAllocation(Guid financialSettlementId, Guid feeDemandId, decimal allocatedAmount)
    {
        if (financialSettlementId == Guid.Empty) throw new DomainException("FinancialSettlementId cannot be empty.");
        if (feeDemandId == Guid.Empty) throw new DomainException("FeeDemandId cannot be empty.");
        if (allocatedAmount <= 0) throw new DomainException("Allocated amount must be greater than zero.");

        FinancialSettlementId = financialSettlementId;
        FeeDemandId = feeDemandId;
        AllocatedAmount = allocatedAmount;
    }
}
