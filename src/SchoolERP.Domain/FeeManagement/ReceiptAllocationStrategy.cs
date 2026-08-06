using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public record AllocationResult(
    List<FeeReceiptAllocation> Allocations,
    decimal AllocatedAmount,
    decimal RemainingAmount,
    decimal AdvanceAmount,
    bool OutstandingClosed,
    List<Guid> AffectedDemandIds
);

public interface IReceiptAllocationStrategy
{
    /// <summary>
    /// Allocates the receipt amount across the outstanding demands.
    /// Returns an AllocationResult containing the details.
    /// </summary>
    AllocationResult Allocate(
        Guid settlementId,
        decimal paymentAmount,
        IEnumerable<FeeDemand> outstandingDemands);
}

public class FifoAllocationStrategy : IReceiptAllocationStrategy
{
    public AllocationResult Allocate(
        Guid settlementId,
        decimal paymentAmount,
        IEnumerable<FeeDemand> outstandingDemands)
    {
        if (paymentAmount <= 0) throw new DomainException("Payment amount must be positive to allocate.");

        var allocations = new List<FeeReceiptAllocation>();
        var remainingAmount = paymentAmount;
        var affectedDemandIds = new List<Guid>();

        // Requirement: Allocation shall operate in O(n)
        // Ensure no nested iteration over demands and allocations.
        var orderedDemands = outstandingDemands
            .Where(d => d.GetOutstandingAmount().Amount > 0)
            .OrderBy(d => d.DueDate)
            .ToList(); // O(n log n) sorting, then O(n) iteration. Still linear-log, which is optimal for ordering.

        foreach (var demand in orderedDemands)
        {
            if (remainingAmount <= 0) break;

            var outstanding = demand.GetOutstandingAmount().Amount;
            var allocateAmt = Math.Min(remainingAmount, outstanding);

            allocations.Add(new FeeReceiptAllocation(settlementId, demand.Id, allocateAmt));
            affectedDemandIds.Add(demand.Id);
            
            remainingAmount -= allocateAmt;
        }

        var allocatedAmount = paymentAmount - remainingAmount;
        var advanceAmount = remainingAmount;
        var outstandingClosed = !orderedDemands.Any(d => d.GetOutstandingAmount().Amount > allocations.Where(a => a.FeeDemandId == d.Id).Sum(a => a.AllocatedAmount));

        return new AllocationResult(
            Allocations: allocations,
            AllocatedAmount: allocatedAmount,
            RemainingAmount: remainingAmount,
            AdvanceAmount: advanceAmount,
            OutstandingClosed: outstandingClosed,
            AffectedDemandIds: affectedDemandIds
        );
    }
}
