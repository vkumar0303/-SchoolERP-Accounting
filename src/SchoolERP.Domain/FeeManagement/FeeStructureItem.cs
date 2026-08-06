using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FeeStructureItem : Entity
{
    public Guid FeeStructureId { get; private set; }
    public Guid FeeHeadId { get; private set; }
    public decimal Amount { get; private set; }

    protected FeeStructureItem() { }

    internal FeeStructureItem(Guid feeStructureId, Guid feeHeadId, decimal amount)
    {
        if (feeStructureId == Guid.Empty) throw new DomainException("FeeStructureId cannot be empty.");
        if (feeHeadId == Guid.Empty) throw new DomainException("FeeHeadId cannot be empty.");
        if (amount <= 0) throw new DomainException("Amount must be greater than zero.");

        FeeStructureId = feeStructureId;
        FeeHeadId = feeHeadId;
        Amount = amount;
    }
}
