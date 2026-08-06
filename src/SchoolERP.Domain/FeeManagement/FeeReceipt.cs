using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FeeReceipt : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid StudentId { get; private set; }
    public string ReceiptNumber { get; private set; }
    public decimal TotalAmount { get; private set; }
    public PaymentMode Mode { get; private set; }
    public ReceiptStatus Status { get; private set; }
    public string ReferenceNumber { get; private set; } // e.g. Cheque No, Transaction ID
    public DateOnly ReceiptDate { get; private set; }
    
    public decimal AdvanceGenerated { get; private set; }

    public ReceiptPayment? PaymentDetails { get; private set; }

    private readonly List<FeeReceiptAllocation> _allocations = new();
    public IReadOnlyCollection<FeeReceiptAllocation> Allocations => _allocations.AsReadOnly();

    protected FeeReceipt() { }

    public FeeReceipt(Guid organizationId, Guid studentId, string receiptNumber, decimal totalAmount, PaymentMode mode, string referenceNumber, DateOnly receiptDate)
    {
        if (organizationId == Guid.Empty) throw new DomainException("OrganizationId cannot be empty.");
        if (studentId == Guid.Empty) throw new DomainException("StudentId cannot be empty.");
        if (string.IsNullOrWhiteSpace(receiptNumber)) throw new DomainException("ReceiptNumber cannot be blank.");
        if (totalAmount <= 0) throw new DomainException("TotalAmount must be greater than zero.");

        OrganizationId = organizationId;
        StudentId = studentId;
        ReceiptNumber = receiptNumber.Trim();
        TotalAmount = totalAmount;
        Mode = mode;
        Status = ReceiptStatus.Initiated;
        ReferenceNumber = referenceNumber?.Trim() ?? string.Empty;
        ReceiptDate = receiptDate;
        AdvanceGenerated = 0;
    }
    
    public void AddPaymentDetails(string gateway, string bank, string status)
    {
        PaymentDetails = new ReceiptPayment(Id, Mode, TotalAmount, ReferenceNumber, gateway, bank, status);
    }

    public void ProcessAllocation(IEnumerable<FeeDemand> demands, IReceiptAllocationStrategy strategy)
    {
        if (Status != ReceiptStatus.Initiated && Status != ReceiptStatus.Pending)
            throw new DomainException("Can only allocate an Initiated or Pending receipt.");

        var (newAllocations, unallocated) = strategy.Allocate(Id, TotalAmount, demands);
        
        // Strictly apply allocations to demands
        foreach (var alloc in newAllocations)
        {
            var demand = demands.First(d => d.Id == alloc.FeeDemandId);
            demand.RecordPayment(new Money(alloc.AllocatedAmount, demand.BaseAmount.Currency));
            _allocations.Add(alloc);
        }

        AdvanceGenerated = unallocated;
        Status = ReceiptStatus.Successful;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkPosted()
    {
        if (Status != ReceiptStatus.Successful)
            throw new DomainException("Only successful receipts can be posted to accounting.");
        
        Status = ReceiptStatus.Posted;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Reverse(IEnumerable<FeeDemand> demands)
    {
        if (Status != ReceiptStatus.Successful && Status != ReceiptStatus.Posted)
            throw new DomainException("Only Successful or Posted receipts can be reversed.");

        // Un-apply allocations from demands
        foreach (var alloc in _allocations)
        {
            var demand = demands.FirstOrDefault(d => d.Id == alloc.FeeDemandId);
            if (demand == null) throw new DomainException($"Demand {alloc.FeeDemandId} not found to reverse.");
            
            demand.ReversePayment(new Money(alloc.AllocatedAmount, demand.BaseAmount.Currency));
        }

        Status = ReceiptStatus.Reversed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

public class ReceiptPayment : Entity
{
    public Guid FeeReceiptId { get; private set; }
    public PaymentMode Mode { get; private set; }
    public decimal Amount { get; private set; }
    public string Reference { get; private set; }
    public string Gateway { get; private set; }
    public string Bank { get; private set; }
    public string Status { get; private set; }

    protected ReceiptPayment() { }

    internal ReceiptPayment(Guid feeReceiptId, PaymentMode mode, decimal amount, string reference, string gateway, string bank, string status)
    {
        FeeReceiptId = feeReceiptId;
        Mode = mode;
        Amount = amount;
        Reference = reference;
        Gateway = gateway;
        Bank = bank;
        Status = status;
    }
}
