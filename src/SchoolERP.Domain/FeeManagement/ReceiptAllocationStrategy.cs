using System;
using System.Collections.Generic;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public interface IReceiptAllocationStrategy
{
    /// <summary>
    /// Allocates the receipt amount across the outstanding demands.
    /// Returns a list of allocations and the remaining unallocated amount (Advance).
    /// </summary>
    (List<FeeReceiptAllocation> Allocations, decimal UnallocatedAmount) Allocate(
        Guid receiptId,
        decimal receiptAmount,
        IEnumerable<FeeDemand> outstandingDemands);
}

public class DefaultReceiptAllocationStrategy : IReceiptAllocationStrategy
{
    public (List<FeeReceiptAllocation> Allocations, decimal UnallocatedAmount) Allocate(
        Guid receiptId,
        decimal receiptAmount,
        IEnumerable<FeeDemand> outstandingDemands)
    {
        if (receiptAmount <= 0) throw new DomainException("Receipt amount must be positive to allocate.");

        var allocations = new List<FeeReceiptAllocation>();
        var remainingAmount = receiptAmount;

        // Determine Priority:
        // By default, demands ordered by DueDate ascending (Oldest first).
        // Since adjustments (late fee, fine) are rolled into the Demand's GetOutstandingAmount(), 
        // we just pay off oldest demands first.
        
        var orderedDemands = outstandingDemands
            .Where(d => d.GetOutstandingAmount().Amount > 0)
            .OrderBy(d => d.DueDate)
            .ToList();

        foreach (var demand in orderedDemands)
        {
            if (remainingAmount <= 0) break;

            var outstanding = demand.GetOutstandingAmount().Amount;
            var allocateAmt = Math.Min(remainingAmount, outstanding);

            allocations.Add(new FeeReceiptAllocation(receiptId, demand.Id, allocateAmt));
            remainingAmount -= allocateAmt;
        }

        return (allocations, remainingAmount);
    }
}
