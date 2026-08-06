using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FeeDemand : Entity
{
    public Guid StudentFeeAssignmentId { get; private set; }
    public Guid InstallmentId { get; private set; }
    
    public DateOnly DemandDate { get; private set; }
    public DateOnly DueDate { get; private set; }
    
    public decimal BaseAmount { get; private set; }
    public decimal AmountPaid { get; private set; }
    
    public FeeDemandStatus Status { get; private set; }

    private readonly List<FeeAdjustment> _adjustments = new();
    public IReadOnlyCollection<FeeAdjustment> Adjustments => _adjustments.AsReadOnly();

    protected FeeDemand() { }

    internal FeeDemand(Guid studentFeeAssignmentId, Guid installmentId, DateOnly demandDate, DateOnly dueDate, decimal baseAmount)
    {
        if (studentFeeAssignmentId == Guid.Empty) throw new DomainException("StudentFeeAssignmentId cannot be empty.");
        if (installmentId == Guid.Empty) throw new DomainException("InstallmentId cannot be empty.");
        if (baseAmount < 0) throw new DomainException("BaseAmount cannot be negative.");

        StudentFeeAssignmentId = studentFeeAssignmentId;
        InstallmentId = installmentId;
        DemandDate = demandDate;
        DueDate = dueDate;
        BaseAmount = baseAmount;
        AmountPaid = 0;
        Status = FeeDemandStatus.Draft;
    }

    public decimal GetTotalAmountDue()
    {
        var adjustmentsImpact = _adjustments.Sum(a => a.GetImpactOnDemand());
        return BaseAmount + adjustmentsImpact;
    }

    public decimal GetOutstandingAmount()
    {
        return GetTotalAmountDue() - AmountPaid;
    }

    public void FinalizeDemand()
    {
        if (Status != FeeDemandStatus.Draft) throw new DomainException("Can only finalize Draft demands.");
        Status = FeeDemandStatus.Generated;
    }

    public void AddAdjustment(FeeAdjustment adjustment)
    {
        if (Status == FeeDemandStatus.Cancelled) throw new DomainException("Cannot adjust a cancelled demand.");
        
        // Concessions and Scholarships cannot exceed the outstanding amount
        var impact = adjustment.GetImpactOnDemand();
        if (impact < 0)
        {
            var reduction = Math.Abs(impact);
            if (reduction > GetOutstandingAmount())
                throw new DomainException("Reductions (Concession/Scholarship) cannot exceed the current outstanding amount.");
        }

        _adjustments.Add(adjustment);
        EvaluateStatus();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void RecordPayment(decimal amount)
    {
        if (Status == FeeDemandStatus.Cancelled) throw new DomainException("Cannot pay a cancelled demand.");
        if (amount <= 0) throw new DomainException("Payment amount must be greater than zero.");
        
        var outstanding = GetOutstandingAmount();
        if (amount > outstanding) throw new DomainException("Cannot pay more than the outstanding amount on this demand.");

        AmountPaid += amount;
        EvaluateStatus();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void ReversePayment(decimal amount)
    {
        if (amount <= 0) throw new DomainException("Reversal amount must be greater than zero.");
        if (AmountPaid < amount) throw new DomainException("Cannot reverse more than what has been paid.");

        AmountPaid -= amount;
        EvaluateStatus();
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Cancel()
    {
        if (Status == FeeDemandStatus.Paid || Status == FeeDemandStatus.PartiallyPaid || AmountPaid > 0)
            throw new DomainException("Cannot cancel a demand that has payments against it. Reverse the payments first.");

        Status = FeeDemandStatus.Cancelled;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private void EvaluateStatus()
    {
        if (Status == FeeDemandStatus.Cancelled) return;
        if (Status == FeeDemandStatus.Draft) return;

        var outstanding = GetOutstandingAmount();
        
        if (AmountPaid == 0)
        {
            Status = FeeDemandStatus.Generated;
        }
        else if (outstanding == 0)
        {
            Status = FeeDemandStatus.Paid;
        }
        else
        {
            Status = FeeDemandStatus.PartiallyPaid;
        }
    }
}
