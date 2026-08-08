using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.FeeManagement.Events;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FinancialSettlement : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid StudentId { get; private set; }
    public Guid AcademicSessionId { get; private set; }
    
    // Idempotency and Traceability
    public Guid SettlementRequestId { get; private set; }
    public int SettlementVersion { get; private set; }
    public Guid GeneratedByUserId { get; private set; }
    public string CreatedFrom { get; private set; }
    public string SourceSystem { get; private set; }
    public string ExternalReference { get; private set; }

    public SettlementType Type { get; private set; }
    public SettlementStatus Status { get; private set; }

    public bool IsReversal { get; private set; }
    public Guid? OriginalSettlementId { get; private set; }
    public ReversalReason? ReversalReason { get; private set; }

    public PaymentMethod PaymentMethod { get; private set; }
    public FeeReceipt? Receipt { get; private set; }

    private readonly List<FeeReceiptAllocation> _allocations = new();
    public IReadOnlyCollection<FeeReceiptAllocation> Allocations => _allocations.AsReadOnly();

    protected FinancialSettlement() { }

    public FinancialSettlement(
        Guid organizationId, 
        Guid studentId, 
        Guid academicSessionId, 
        Guid settlementRequestId,
        SettlementType type,
        PaymentMethod paymentMethod,
        Guid generatedByUserId,
        string createdFrom = "System",
        string sourceSystem = "FeeManagement",
        string externalReference = "")
    {
        if (organizationId == Guid.Empty) throw new DomainException("OrganizationId is required.");
        if (studentId == Guid.Empty) throw new DomainException("StudentId is required.");
        if (academicSessionId == Guid.Empty) throw new DomainException("AcademicSessionId is required.");
        if (settlementRequestId == Guid.Empty) throw new DomainException("SettlementRequestId is required for idempotency.");
        
        OrganizationId = organizationId;
        StudentId = studentId;
        AcademicSessionId = academicSessionId;
        SettlementRequestId = settlementRequestId;
        Type = type;
        PaymentMethod = paymentMethod ?? throw new DomainException("PaymentMethod is required.");
        
        GeneratedByUserId = generatedByUserId;
        CreatedFrom = createdFrom;
        SourceSystem = sourceSystem;
        ExternalReference = externalReference ?? string.Empty;

        SettlementVersion = 1;
        Status = SettlementStatus.Draft;
        IsReversal = false;
        
        AddDomainEvent(new SettlementCreatedEvent(Id));
    }

    public decimal GetAllocatedAmount() => _allocations.Sum(a => a.AllocatedAmount);
    public decimal GetAdvanceAmount() => PaymentMethod.Amount - GetAllocatedAmount();

    public void ValidateSettlement()
    {
        if (Status != SettlementStatus.Draft)
            throw new DomainException($"Cannot validate from state {Status}");

        PaymentMethod.Validate();
        Status = SettlementStatus.Validated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Allocate(IEnumerable<FeeDemand> outstandingDemands, IReceiptAllocationStrategy strategy)
    {
        if (Status != SettlementStatus.Validated)
            throw new DomainException($"Cannot allocate from state {Status}");

        var result = strategy.Allocate(Id, PaymentMethod.Amount, outstandingDemands);

        foreach (var alloc in result.Allocations)
        {
            var demand = outstandingDemands.First(d => d.Id == alloc.FeeDemandId);
            demand.RecordPayment(new Money(alloc.AllocatedAmount, demand.BaseAmount.Currency));
            _allocations.Add(alloc);
        }

        Status = SettlementStatus.Allocated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void AllocateReversal(IEnumerable<FeeDemand> demands, IEnumerable<FeeReceiptAllocation> originalAllocations)
    {
        if (Status != SettlementStatus.Validated)
            throw new DomainException($"Cannot allocate reversal from state {Status}");

        foreach (var originalAlloc in originalAllocations)
        {
            var demand = demands.First(d => d.Id == originalAlloc.FeeDemandId);
            demand.ReversePayment(new Money(originalAlloc.AllocatedAmount, demand.BaseAmount.Currency));
            _allocations.Add(new FeeReceiptAllocation(Id, demand.Id, -originalAlloc.AllocatedAmount, true));
        }

        Status = SettlementStatus.Allocated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void AllocateRefund(IEnumerable<FeeDemand> demands, decimal refundAmount, IEnumerable<FeeReceiptAllocation> originalAllocations)
    {
        if (Status != SettlementStatus.Validated)
            throw new DomainException($"Cannot allocate refund from state {Status}");

        var remainingRefund = refundAmount;
        foreach (var originalAlloc in originalAllocations.OrderByDescending(a => a.Id))
        {
            if (remainingRefund <= 0) break;

            var refundAllocAmount = Math.Min(remainingRefund, originalAlloc.AllocatedAmount);
            var demand = demands.First(d => d.Id == originalAlloc.FeeDemandId);
            
            demand.ReversePayment(new Money(refundAllocAmount, demand.BaseAmount.Currency));
            _allocations.Add(new FeeReceiptAllocation(Id, demand.Id, -refundAllocAmount, true));

            remainingRefund -= refundAllocAmount;
        }

        Status = SettlementStatus.Allocated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void CompleteSettlement(string receiptNumber, DateOnly receiptDate)
    {
        if (Status != SettlementStatus.Allocated)
            throw new DomainException($"Cannot complete settlement from state {Status}");

        Receipt = new FeeReceipt(receiptNumber, receiptDate);
        Status = SettlementStatus.Settled;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new SettlementCompletedEvent(Id));
    }

    public void MarkPostingPending()
    {
        if (Status != SettlementStatus.Settled)
            throw new DomainException($"Cannot mark posting pending from state {Status}");

        if (!PaymentMethod.CanBePosted())
            throw new DomainException($"Payment method {PaymentMethod.GetType().Name} cannot be posted at this time.");

        Status = SettlementStatus.PostingPending;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkPosted()
    {
        if (Status != SettlementStatus.PostingPending)
            throw new DomainException($"Cannot mark posted from state {Status}");

        Status = SettlementStatus.Posted;
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new SettlementPostedEvent(Id));
    }

    public void Archive()
    {
        if (Status != SettlementStatus.Posted)
            throw new DomainException($"Cannot archive from state {Status}");

        Status = SettlementStatus.Archived;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void VoidSettlement(IEnumerable<FeeDemand> demands, ReversalReason reason)
    {
        if (Status == SettlementStatus.Archived)
            throw new DomainException("Cannot void an archived settlement.");

        if (Status == SettlementStatus.Posted || Status == SettlementStatus.PostingPending)
            throw new DomainException("Cannot void a settlement that is already posted or pending posting. Use a Reversal workflow.");

        // Un-apply allocations
        foreach (var alloc in _allocations)
        {
            var demand = demands.FirstOrDefault(d => d.Id == alloc.FeeDemandId);
            if (demand != null)
            {
                demand.ReversePayment(new Money(alloc.AllocatedAmount, demand.BaseAmount.Currency));
            }
        }

        Status = SettlementStatus.Voided;
        ReversalReason = reason ?? throw new DomainException("Reason is required for voiding.");
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new SettlementVoidedEvent(Id));
    }

    public void MarkReversed(ReversalReason reason, Guid reversalSettlementId)
    {
        if (Status != SettlementStatus.Posted)
            throw new DomainException($"Cannot mark reversed from state {Status}. Only posted settlements can be reversed.");

        Status = SettlementStatus.Reversed;
        ReversalReason = reason ?? throw new DomainException("Reason is required for reversal.");
        UpdatedAt = DateTimeOffset.UtcNow;

        AddDomainEvent(new SettlementReversedEvent(Id, reversalSettlementId));
    }

    // Factory method for Reversal Settlements
    public static FinancialSettlement CreateReversal(
        FinancialSettlement original, 
        Guid newRequestId, 
        PaymentMethod negativePaymentMethod, 
        ReversalReason reason,
        Guid generatedByUserId)
    {
        if (original.Status == SettlementStatus.Reversed)
            throw new DomainException("Settlement already reversed");

        if (original.Status != SettlementStatus.Posted && original.Status != SettlementStatus.Archived)
            throw new DomainException("Only posted or archived settlements can be reversed.");

        if (negativePaymentMethod.Amount >= 0)
            throw new DomainException("Reversal payment method must have a negative amount.");

        var reversal = new FinancialSettlement(
            original.OrganizationId,
            original.StudentId,
            original.AcademicSessionId,
            newRequestId,
            SettlementType.Refund,
            negativePaymentMethod,
            generatedByUserId,
            "ReversalEngine",
            original.SourceSystem,
            original.ExternalReference)
        {
            IsReversal = true,
            OriginalSettlementId = original.Id,
            ReversalReason = reason
        };

        return reversal;
    }
}
