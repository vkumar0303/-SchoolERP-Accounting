using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Domain.Tests.FeeManagement;

[Trait("Category", "FeeDomain")]
public class ReceiptAllocationStrategyTests
{
    private readonly IReceiptAllocationStrategy _strategy;

    public ReceiptAllocationStrategyTests()
    {
        _strategy = new FifoAllocationStrategy();
    }

    private FeeDemand CreateDemand(DateOnly dueDate, decimal amount)
    {
        var assignment = new StudentFeeAssignment(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        assignment.GenerateDemandForTest(Guid.NewGuid(), dueDate.AddDays(-15), dueDate, new Money(amount));
        return assignment.Demands.First();
    }

    [Fact]
    public void Allocate_ExactAmount_ShouldPayOffFully()
    {
        var demand = CreateDemand(new DateOnly(2023, 6, 1), 1000m);
        var receiptId = Guid.NewGuid();

        var result = _strategy.Allocate(receiptId, 1000m, new[] { demand });

        result.Allocations.Should().HaveCount(1);
        result.Allocations.First().AllocatedAmount.Should().Be(1000m);
        result.RemainingAmount.Should().Be(0);
    }

    [Fact]
    public void Allocate_PartialAmount_ShouldPayOffPartially()
    {
        var demand = CreateDemand(new DateOnly(2023, 6, 1), 1000m);
        var receiptId = Guid.NewGuid();

        var result = _strategy.Allocate(receiptId, 400m, new[] { demand });

        result.Allocations.Should().HaveCount(1);
        result.Allocations.First().AllocatedAmount.Should().Be(400m);
        result.RemainingAmount.Should().Be(0);
    }

    [Fact]
    public void Allocate_Overpayment_ShouldReturnUnallocated()
    {
        var demand = CreateDemand(new DateOnly(2023, 6, 1), 1000m);
        var receiptId = Guid.NewGuid();

        var result = _strategy.Allocate(receiptId, 1500m, new[] { demand });

        result.Allocations.Should().HaveCount(1);
        result.Allocations.First().AllocatedAmount.Should().Be(1000m);
        result.RemainingAmount.Should().Be(500m);
    }

    [Fact]
    public void Allocate_MultipleDemands_ShouldAllocateToOldestFirst()
    {
        var demand1 = CreateDemand(new DateOnly(2023, 7, 1), 1000m);
        var demand2 = CreateDemand(new DateOnly(2023, 6, 1), 1000m); // Oldest
        var receiptId = Guid.NewGuid();

        var result = _strategy.Allocate(receiptId, 1200m, new[] { demand1, demand2 });

        result.Allocations.Should().HaveCount(2);
        
        // Should pay demand2 fully (oldest)
        var alloc2 = result.Allocations.First(a => a.FeeDemandId == demand2.Id);
        alloc2.AllocatedAmount.Should().Be(1000m);

        // Should pay demand1 partially
        var alloc1 = result.Allocations.First(a => a.FeeDemandId == demand1.Id);
        alloc1.AllocatedAmount.Should().Be(200m);

        result.RemainingAmount.Should().Be(0);
    }

    [Fact]
    public void Allocate_DemandWithLateFee_ShouldIncludeLateFeeInOutstanding()
    {
        var demand = CreateDemand(new DateOnly(2023, 6, 1), 1000m);
        var lateFee = new LateFee(demand.Id, new Money(50m), new DateOnly(2023, 6, 20), "Late");
        demand.AddAdjustment(lateFee);
        // Total Outstanding is now 1050

        var receiptId = Guid.NewGuid();

        var result = _strategy.Allocate(receiptId, 1050m, new[] { demand });

        result.Allocations.Should().HaveCount(1);
        result.Allocations.First().AllocatedAmount.Should().Be(1050m);
        result.RemainingAmount.Should().Be(0);
    }
}
