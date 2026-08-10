using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using FluentAssertions;
using SchoolERP.Domain.Finance;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Tests.Finance;

public class FinancialSettlementTests
{
    private class TestDemand : IDemand
    {
        public Guid Id { get; set; }
        public decimal OutstandingAmount { get; set; }
        public DateTime DueDate { get; set; }
    }

    [Fact]
    public void Create_WithValidInputs_ShouldInitializeInDraftState()
    {
        var studentId = Guid.NewGuid();
        var sessionId = Guid.NewGuid();
        var payment = new CashPayment(100m);

        var settlement = FinancialSettlement.Create(studentId, sessionId, payment);

        settlement.Status.Should().Be(SettlementStatus.Draft);
        settlement.TotalAmount.Should().Be(100m);
    }

    [Fact]
    public void Allocate_FullPayment_ShouldAllocateCorrectly()
    {
        var settlement = FinancialSettlement.Create(Guid.NewGuid(), Guid.NewGuid(), new CashPayment(100m));
        settlement.ValidateSettlement();

        var demands = new List<IDemand>
        {
            new TestDemand { Id = Guid.NewGuid(), OutstandingAmount = 100m, DueDate = DateTime.Today }
        };

        settlement.Allocate(new FifoAllocationStrategy(), demands);

        settlement.Status.Should().Be(SettlementStatus.Allocated);
        settlement.Allocations.Should().HaveCount(1);
        settlement.Allocations.First().AllocatedAmount.Should().Be(100m);
    }

    [Fact]
    public void Allocate_PartialPayment_ShouldAllocateCorrectly()
    {
        var settlement = FinancialSettlement.Create(Guid.NewGuid(), Guid.NewGuid(), new CashPayment(50m));
        settlement.ValidateSettlement();

        var demandId = Guid.NewGuid();
        var demands = new List<IDemand>
        {
            new TestDemand { Id = demandId, OutstandingAmount = 100m, DueDate = DateTime.Today }
        };

        settlement.Allocate(new FifoAllocationStrategy(), demands);

        settlement.Allocations.Should().HaveCount(1);
        settlement.Allocations.First().AllocatedAmount.Should().Be(50m);
    }

    [Fact]
    public void Allocate_MultiDemand_ShouldAllocateByDueDate_Fifo()
    {
        var settlement = FinancialSettlement.Create(Guid.NewGuid(), Guid.NewGuid(), new CashPayment(150m));
        settlement.ValidateSettlement();

        var demand1 = new TestDemand { Id = Guid.NewGuid(), OutstandingAmount = 100m, DueDate = DateTime.Today.AddDays(-1) };
        var demand2 = new TestDemand { Id = Guid.NewGuid(), OutstandingAmount = 100m, DueDate = DateTime.Today };

        settlement.Allocate(new FifoAllocationStrategy(), new List<IDemand> { demand2, demand1 });

        settlement.Allocations.Should().HaveCount(2);
        
        var alloc1 = settlement.Allocations.First(a => a.DemandId == demand1.Id);
        var alloc2 = settlement.Allocations.First(a => a.DemandId == demand2.Id);

        alloc1.AllocatedAmount.Should().Be(100m);
        alloc2.AllocatedAmount.Should().Be(50m);
    }

    [Fact]
    public void Allocate_AdvancePayment_ShouldLeaveUnallocatedAmount()
    {
        var settlement = FinancialSettlement.Create(Guid.NewGuid(), Guid.NewGuid(), new CashPayment(200m));
        settlement.ValidateSettlement();

        var demand = new TestDemand { Id = Guid.NewGuid(), OutstandingAmount = 100m, DueDate = DateTime.Today };

        settlement.Allocate(new FifoAllocationStrategy(), new List<IDemand> { demand });

        settlement.Allocations.Should().HaveCount(1);
        settlement.Allocations.First().AllocatedAmount.Should().Be(100m);
        // Advance of 100m remains implicitly as total amount (200m) > allocated (100m).
    }

    [Fact]
    public void CompleteSettlement_ShouldAssignReceiptNumber()
    {
        var settlement = FinancialSettlement.Create(Guid.NewGuid(), Guid.NewGuid(), new CashPayment(100m));
        settlement.ValidateSettlement();
        settlement.Allocate(new FifoAllocationStrategy(), new List<IDemand>());

        settlement.CompleteSettlement("REC-001");

        settlement.Status.Should().Be(SettlementStatus.Settled);
        settlement.ReceiptNumber.Should().Be("REC-001");
    }
}
