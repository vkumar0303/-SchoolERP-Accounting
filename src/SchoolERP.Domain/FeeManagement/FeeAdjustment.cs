using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public abstract class FeeAdjustment : Entity
{
    public Guid FeeDemandId { get; private set; }
    public AdjustmentType Type { get; private set; }
    public Money Amount { get; private set; }
    public DateOnly EffectiveDate { get; private set; }
    public string Reason { get; private set; }
    
    // Approval metadata if needed could go here
    public string ApprovedBy { get; private set; }

    protected FeeAdjustment() { } // EF Core

    protected FeeAdjustment(Guid feeDemandId, AdjustmentType type, Money amount, DateOnly effectiveDate, string reason, string? approvedBy = null)
    {
        if (feeDemandId == Guid.Empty) throw new DomainException("FeeDemandId cannot be empty.");
        if (amount.Amount <= 0) throw new DomainException("Adjustment amount must be strictly greater than zero. The direction of adjustment is determined by the specific subclass.");
        
        FeeDemandId = feeDemandId;
        Type = type;
        Amount = amount;
        EffectiveDate = effectiveDate;
        Reason = reason?.Trim() ?? string.Empty;
        ApprovedBy = approvedBy;
    }

    /// <summary>
    /// Determines how this adjustment affects the total demand amount.
    /// E.g. Concessions reduce demand (-), Late Fees increase demand (+).
    /// </summary>
    public abstract Money GetImpactOnDemand();
}

public class Concession : FeeAdjustment
{
    protected Concession() { }
    public Concession(Guid feeDemandId, Money amount, DateOnly effectiveDate, string reason, string approvedBy) 
        : base(feeDemandId, AdjustmentType.Concession, amount, effectiveDate, reason, approvedBy)
    {
        if (string.IsNullOrWhiteSpace(approvedBy)) throw new DomainException("Concession must be approved.");
    }
    public override Money GetImpactOnDemand() => new Money(-Amount.Amount, Amount.Currency);
}

public class Scholarship : FeeAdjustment
{
    protected Scholarship() { }
    public Scholarship(Guid feeDemandId, Money amount, DateOnly effectiveDate, string reason, string approvedBy) 
        : base(feeDemandId, AdjustmentType.Scholarship, amount, effectiveDate, reason, approvedBy)
    {
        if (string.IsNullOrWhiteSpace(approvedBy)) throw new DomainException("Scholarship must be approved.");
    }
    public override Money GetImpactOnDemand() => new Money(-Amount.Amount, Amount.Currency);
}

public class LateFee : FeeAdjustment
{
    protected LateFee() { }
    public LateFee(Guid feeDemandId, Money amount, DateOnly effectiveDate, string reason) 
        : base(feeDemandId, AdjustmentType.LateFee, amount, effectiveDate, reason)
    {
    }
    public override Money GetImpactOnDemand() => Amount;
}

public class Fine : FeeAdjustment
{
    protected Fine() { }
    public Fine(Guid feeDemandId, Money amount, DateOnly effectiveDate, string reason) 
        : base(feeDemandId, AdjustmentType.Fine, amount, effectiveDate, reason)
    {
    }
    public override Money GetImpactOnDemand() => Amount;
}

public class ManualAdjustment : FeeAdjustment
{
    private readonly Money _impact;

    protected ManualAdjustment() { }
    public ManualAdjustment(Guid feeDemandId, Money amount, bool isIncrease, DateOnly effectiveDate, string reason, string approvedBy) 
        : base(feeDemandId, AdjustmentType.ManualAdjustment, amount, effectiveDate, reason, approvedBy)
    {
        if (string.IsNullOrWhiteSpace(approvedBy)) throw new DomainException("Manual adjustments must be approved.");
        _impact = isIncrease ? amount : new Money(-amount.Amount, amount.Currency);
    }
    
    public override Money GetImpactOnDemand() => _impact;
}
