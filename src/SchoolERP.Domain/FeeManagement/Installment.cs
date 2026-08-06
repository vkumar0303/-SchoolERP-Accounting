using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class Installment : Entity
{
    public Guid FeeStructureId { get; private set; }
    public string Name { get; private set; }
    public DateOnly DueDate { get; private set; }
    public int GracePeriodDays { get; private set; }
    public int Sequence { get; private set; }
    public Money Amount { get; private set; }

    protected Installment() { }

    internal Installment(Guid feeStructureId, string name, DateOnly dueDate, int gracePeriodDays, int sequence, Money amount)
    {
        if (feeStructureId == Guid.Empty) throw new DomainException("FeeStructureId cannot be empty.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Installment name cannot be blank.");
        if (gracePeriodDays < 0) throw new DomainException("Grace period cannot be negative.");
        if (sequence <= 0) throw new DomainException("Sequence must be greater than zero.");
        if (amount.Amount < 0) throw new DomainException("Amount cannot be negative.");

        FeeStructureId = feeStructureId;
        Name = name.Trim();
        DueDate = dueDate;
        GracePeriodDays = gracePeriodDays;
        Sequence = sequence;
        Amount = amount;
    }
}
