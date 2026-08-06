using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FeeDemand : Entity
{
    public Guid StudentFeeAssignmentId { get; private set; }
    public Guid InstallmentId { get; private set; }
    public Guid AcademicSessionId { get; private set; }
    public int FeeStructureVersion { get; private set; }
    
    public DateOnly DemandDate { get; private set; }
    public DateOnly DueDate { get; private set; }
    
    public string? DemandNumber { get; private set; }
    public DateTimeOffset? GeneratedOn { get; private set; }
    public Guid? GeneratedByUserId { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();
    
    public Money BaseAmount { get; private set; }
    public Money AmountPaid { get; private set; }
    
    public FeeDemandStatus Status { get; private set; }

    private readonly List<FeeAdjustment> _adjustments = new();
    public IReadOnlyCollection<FeeAdjustment> Adjustments => _adjustments.AsReadOnly();

    protected FeeDemand() { }

    internal FeeDemand(Guid studentFeeAssignmentId, Guid installmentId, DateOnly demandDate, DateOnly dueDate, Money baseAmount, Guid academicSessionId, int feeStructureVersion)
    {
        if (studentFeeAssignmentId == Guid.Empty) throw new DomainException("StudentFeeAssignmentId cannot be empty.");
        if (installmentId == Guid.Empty) throw new DomainException("InstallmentId cannot be empty.");
        if (academicSessionId == Guid.Empty) throw new DomainException("AcademicSessionId cannot be empty.");
        if (baseAmount.Amount < 0) throw new DomainException("BaseAmount cannot be negative.");

        StudentFeeAssignmentId = studentFeeAssignmentId;
        InstallmentId = installmentId;
        AcademicSessionId = academicSessionId;
        FeeStructureVersion = feeStructureVersion;
        DemandDate = demandDate;
        DueDate = dueDate;
        BaseAmount = new Money(baseAmount.Amount, baseAmount.Currency);
        AmountPaid = Money.Zero(baseAmount.Currency);
        Status = FeeDemandStatus.Draft;
    }

    public Money GetTotalAmountDue()
    {
        var sumImpacts = _adjustments.Select(a => a.GetImpactOnDemand()).ToList();
        var totalImpact = sumImpacts.Count > 0 ? sumImpacts.Aggregate((x, y) => x + y) : Money.Zero(BaseAmount.Currency);
        return BaseAmount + totalImpact;
    }

    public Money GetOutstandingAmount()
    {
        return GetTotalAmountDue() - AmountPaid;
    }

    public void FinalizeDemand()
    {
        if (Status != FeeDemandStatus.Draft) throw new DomainException("Can only finalize Draft demands.");
        Status = FeeDemandStatus.Generated;
    }

    public void Generate(string demandNumber, Guid generatedByUserId)
    {
        if (Status != FeeDemandStatus.Draft) throw new DomainException("Can only generate Draft demands.");
        if (string.IsNullOrWhiteSpace(demandNumber)) throw new DomainException("Demand number cannot be empty.");
        if (generatedByUserId == Guid.Empty) throw new DomainException("GeneratedByUserId cannot be empty.");

        DemandNumber = demandNumber;
        GeneratedOn = DateTimeOffset.UtcNow;
        GeneratedByUserId = generatedByUserId;
        Status = FeeDemandStatus.Generated;
    }

    public void AddAdjustment(FeeAdjustment adjustment)
    {
        if (Status == FeeDemandStatus.Cancelled) throw new DomainException("Cannot adjust a cancelled demand.");
        
        // Concessions and Scholarships cannot exceed the outstanding amount
        var impact = adjustment.GetImpactOnDemand();
        if (impact.Amount < 0)
        {
            var reduction = new Money(Math.Abs(impact.Amount), impact.Currency);
            if (reduction > GetOutstandingAmount())
                throw new DomainException("Reductions (Concession/Scholarship) cannot exceed the current outstanding amount.");
        }

        _adjustments.Add(adjustment);
        EvaluateStatus();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void RecordPayment(Money amount)
    {
        if (Status == FeeDemandStatus.Cancelled) throw new DomainException("Cannot pay a cancelled demand.");
        if (amount.Amount <= 0) throw new DomainException("Payment amount must be greater than zero.");
        
        var outstanding = GetOutstandingAmount();
        if (amount > outstanding) throw new DomainException("Cannot pay more than the outstanding amount on this demand.");

        AmountPaid += amount;
        EvaluateStatus();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void ReversePayment(Money amount)
    {
        if (amount.Amount <= 0) throw new DomainException("Reversal amount must be greater than zero.");
        if (AmountPaid < amount) throw new DomainException("Cannot reverse more than what has been paid.");

        AmountPaid -= amount;
        EvaluateStatus();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Cancel()
    {
        if (Status == FeeDemandStatus.Paid || Status == FeeDemandStatus.PartiallyPaid || AmountPaid.Amount > 0)
            throw new DomainException("Cannot cancel a demand that has payments against it. Reverse the payments first.");

        Status = FeeDemandStatus.Cancelled;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void EvaluateStatus()
    {
        if (Status == FeeDemandStatus.Cancelled) return;
        if (Status == FeeDemandStatus.Draft) return;

        var outstanding = GetOutstandingAmount();
        
        if (outstanding.Amount == 0 && AmountPaid.Amount > 0)
        {
            Status = FeeDemandStatus.Paid;
        }
        else if (AmountPaid.Amount > 0 && outstanding.Amount > 0)
        {
            Status = FeeDemandStatus.PartiallyPaid;
        }
        else if (AmountPaid.Amount == 0 && outstanding.Amount == GetTotalAmountDue().Amount)
        {
            Status = FeeDemandStatus.Generated;
        }
    }
}
