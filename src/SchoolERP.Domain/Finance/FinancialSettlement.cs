using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Finance;

public class FinancialSettlement : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid StudentId { get; private set; }
    public Guid AcademicSessionId { get; private set; }
    
    public decimal TotalAmount { get; private set; }
    public decimal UnallocatedAmount => TotalAmount - _allocations.Sum(a => a.AllocatedAmount);
    
    public SettlementStatus Status { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public string? ReceiptNumber { get; private set; }
    public Guid SettlementRequestId { get; private set; }
    
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    private readonly List<SettlementAllocation> _allocations = new();
    public IReadOnlyCollection<SettlementAllocation> Allocations => _allocations.AsReadOnly();

    private FinancialSettlement() { } // EF Core

    public static FinancialSettlement Create(
        Guid organizationId,
        Guid studentId, 
        Guid academicSessionId, 
        Guid settlementRequestId,
        PaymentMethod paymentMethod)
    {
        return new FinancialSettlement
        {
            Id = Guid.NewGuid(),
            OrganizationId = organizationId,
            StudentId = studentId,
            AcademicSessionId = academicSessionId,
            SettlementRequestId = settlementRequestId,
            PaymentMethod = paymentMethod,
            TotalAmount = paymentMethod.Amount,
            Status = SettlementStatus.Draft,
            CreatedAt = DateTimeOffset.UtcNow
        };
    }

    public void Validate()
    {
        if (Status != SettlementStatus.Draft)
            throw new DomainException($"Cannot validate settlement in status {Status}");

        if (TotalAmount <= 0)
            throw new DomainException("Settlement amount must be greater than zero");
            
        Status = SettlementStatus.Validated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Allocate(IAllocationStrategy strategy, IEnumerable<IDemand> outstandingDemands)
    {
        if (Status != SettlementStatus.Validated)
            throw new DomainException($"Cannot allocate settlement in status {Status}. Must be Validated.");

        var allocations = strategy.Allocate(TotalAmount, outstandingDemands);
        
        foreach (var alloc in allocations)
        {
            _allocations.Add(new SettlementAllocation(this.Id, alloc.DemandId, alloc.Amount));
        }

        Status = SettlementStatus.Allocated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Complete(string receiptNumber)
    {
        if (Status != SettlementStatus.Allocated)
            throw new DomainException($"Cannot complete settlement in status {Status}. Must be Allocated.");
            
        if (string.IsNullOrWhiteSpace(receiptNumber))
            throw new DomainException("Receipt number is required for completion");

        ReceiptNumber = receiptNumber;
        Status = SettlementStatus.Completed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
