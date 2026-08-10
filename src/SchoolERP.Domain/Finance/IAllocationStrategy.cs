using System;
using System.Collections.Generic;
using System.Linq;

namespace SchoolERP.Domain.Finance;

public interface IDemand
{
    Guid Id { get; }
    decimal OutstandingAmount { get; }
    DateTime DueDate { get; }
}

public class AllocationResult
{
    public Guid DemandId { get; set; }
    public decimal Amount { get; set; }
}

public interface IAllocationStrategy
{
    IEnumerable<AllocationResult> Allocate(decimal totalAmount, IEnumerable<IDemand> demands);
}

public class FifoAllocationStrategy : IAllocationStrategy
{
    public IEnumerable<AllocationResult> Allocate(decimal totalAmount, IEnumerable<IDemand> demands)
    {
        var allocations = new List<AllocationResult>();
        decimal remainingAmount = totalAmount;

        var sortedDemands = demands.OrderBy(d => d.DueDate).ToList();

        foreach (var demand in sortedDemands)
        {
            if (remainingAmount <= 0) break;
            if (demand.OutstandingAmount <= 0) continue;

            decimal allocationAmount = Math.Min(remainingAmount, demand.OutstandingAmount);
            allocations.Add(new AllocationResult
            {
                DemandId = demand.Id,
                Amount = allocationAmount
            });

            remainingAmount -= allocationAmount;
        }

        return allocations;
    }
}
