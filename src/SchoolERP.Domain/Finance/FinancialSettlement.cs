using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Finance;

public class FinancialSettlement : Entity
{
    public Guid StudentId { get; private set; }
    public Guid AcademicSessionId { get; private set; }
    public decimal TotalAmount => PaymentMethod?.Amount ?? 0;
    public SettlementStatus Status { get; private set; }
    public PaymentMethod PaymentMethod { get; private set; }
    public string? ReceiptNumber { get; private set; }

    private readonly List<SettlementAllocation> _allocations = new();
    public IReadOnlyCollection<SettlementAllocation> Allocations => _allocations.AsReadOnly();

    protected FinancialSettlement() { }

    private FinancialSettlement(Guid studentId, Guid academicSessionId, PaymentMethod paymentMethod)
    {
        if (studentId == Guid.Empty) throw new DomainException("StudentId is required.");
        if (academicSessionId == Guid.Empty) throw new DomainException("AcademicSessionId is required.");
        
        Id = Guid.NewGuid();
        StudentId = studentId;
        AcademicSessionId = academicSessionId;
        PaymentMethod = paymentMethod ?? throw new DomainException("PaymentMethod is required.");
        Status = SettlementStatus.Draft;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public static FinancialSettlement Create(Guid studentId, Guid academicSessionId, PaymentMethod paymentMethod)
    {
        return new FinancialSettlement(studentId, academicSessionId, paymentMethod);
    }

    public void ValidateSettlement()
    {
        if (Status != SettlementStatus.Draft)
            throw new DomainException($"Cannot validate from state {Status}");

        PaymentMethod.Validate();
        Status = SettlementStatus.Validated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Allocate(IAllocationStrategy strategy, IEnumerable<IDemand> outstandingDemands)
    {
        if (Status != SettlementStatus.Validated)
            throw new DomainException($"Cannot allocate from state {Status}");

        var allocations = strategy.Allocate(TotalAmount, outstandingDemands);

        foreach (var alloc in allocations)
        {
            _allocations.Add(new SettlementAllocation(Id, alloc.DemandId, alloc.AllocatedAmount));
        }

        Status = SettlementStatus.Allocated;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void CompleteSettlement(string receiptNumber)
    {
        if (Status != SettlementStatus.Allocated)
            throw new DomainException($"Cannot complete from state {Status}");
            
        if (string.IsNullOrWhiteSpace(receiptNumber))
            throw new DomainException("Receipt number is required.");

        ReceiptNumber = receiptNumber;
        Status = SettlementStatus.Settled;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
