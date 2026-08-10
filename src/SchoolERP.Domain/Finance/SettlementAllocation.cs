using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Finance;

public class SettlementAllocation : Entity
{
    public Guid FinancialSettlementId { get; private set; }
    public Guid DemandId { get; private set; }
    public decimal AllocatedAmount { get; private set; }

    protected SettlementAllocation() { }

    internal SettlementAllocation(Guid financialSettlementId, Guid demandId, decimal allocatedAmount)
    {
        if (financialSettlementId == Guid.Empty) throw new DomainException("FinancialSettlementId cannot be empty.");
        if (demandId == Guid.Empty) throw new DomainException("DemandId cannot be empty.");
        if (allocatedAmount <= 0) throw new DomainException("Allocated amount must be greater than zero.");

        Id = Guid.NewGuid();
        FinancialSettlementId = financialSettlementId;
        DemandId = demandId;
        AllocatedAmount = allocatedAmount;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
