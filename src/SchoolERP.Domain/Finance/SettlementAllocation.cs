using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Finance;

public class SettlementAllocation : Entity
{
    public Guid FinancialSettlementId { get; private set; }
    public Guid DemandId { get; private set; }
    public decimal AllocatedAmount { get; private set; }

    private SettlementAllocation() { } // EF Core

    internal SettlementAllocation(Guid settlementId, Guid demandId, decimal amount)
    {
        Id = Guid.NewGuid();
        FinancialSettlementId = settlementId;
        DemandId = demandId;
        AllocatedAmount = amount;
    }
}
