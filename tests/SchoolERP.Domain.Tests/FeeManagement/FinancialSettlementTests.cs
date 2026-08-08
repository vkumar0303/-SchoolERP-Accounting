using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Domain.Tests.FeeManagement;

[Trait("Category", "FeeDomain")]
public class FinancialSettlementTests
{
    private readonly Guid _orgId = Guid.NewGuid();
    private readonly Guid _studentId = Guid.NewGuid();
    private readonly Guid _sessionId = Guid.NewGuid();
    private readonly Guid _requestId = Guid.NewGuid();

    [Fact]
    public void Constructor_Valid_ShouldCreateSettlement()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var settlement = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        
        settlement.OrganizationId.Should().Be(_orgId);
        settlement.StudentId.Should().Be(_studentId);
        settlement.SettlementRequestId.Should().Be(_requestId);
        settlement.PaymentMethod.Amount.Should().Be(1000m);
        settlement.Status.Should().Be(SettlementStatus.Draft);
        settlement.Allocations.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_NullPayment_ShouldThrow()
    {
        var action = () => new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, null!, Guid.NewGuid());
        action.Should().Throw<DomainException>().WithMessage("*PaymentMethod is required*");
    }

    [Fact]
    public void ProcessAllocation_Valid_ShouldUpdateDemandsAndSettlementStatus()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var settlement = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        settlement.ValidateSettlement();

        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, Guid.NewGuid());
        assignment.GenerateDemandForTest(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1500m));
        var demand = assignment.Demands.First();

        var strategy = new FifoAllocationStrategy();
        settlement.Allocate(new[] { demand }, strategy);

        settlement.Status.Should().Be(SettlementStatus.Allocated);
        settlement.Allocations.Should().HaveCount(1);
        settlement.Allocations.First().AllocatedAmount.Should().Be(1000m);
        settlement.GetAdvanceAmount().Should().Be(0m);

        demand.AmountPaid.Should().Be(new Money(1000m));
        demand.Status.Should().Be(FeeDemandStatus.PartiallyPaid);
    }

    [Fact]
    public void VoidSettlement_Valid_ShouldReversePaymentsAndChangeStatus()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var settlement = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        settlement.ValidateSettlement();

        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, Guid.NewGuid());
        assignment.GenerateDemandForTest(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        var demand = assignment.Demands.First();

        var strategy = new FifoAllocationStrategy();
        settlement.Allocate(new[] { demand }, strategy);

        // Ensure applied
        demand.AmountPaid.Should().Be(new Money(1000m));
        demand.Status.Should().Be(FeeDemandStatus.Paid);

        // Reverse
        settlement.VoidSettlement(new List<FeeDemand> { demand }, ReversalReason.CancellationRequest);

        settlement.Status.Should().Be(SettlementStatus.Voided);
        demand.AmountPaid.Should().Be(new Money(0m));
        demand.Status.Should().Be(FeeDemandStatus.Generated);
    }

    [Fact]
    public void MarkPosted_SuccessfulSettlement_ShouldChangeToPosted()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var settlement = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        settlement.ValidateSettlement();
        
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, Guid.NewGuid());
        assignment.GenerateDemandForTest(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        
        settlement.Allocate(assignment.Demands, new FifoAllocationStrategy());
        settlement.CompleteSettlement("RCPT-001", DateOnly.FromDateTime(DateTime.UtcNow));
        settlement.MarkPostingPending();
        
        settlement.MarkPosted();
        settlement.Status.Should().Be(SettlementStatus.Posted);
    }

    [Fact]
    public void ProcessAllocation_AlreadyPosted_ShouldThrow()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var settlement = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        settlement.ValidateSettlement();

        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, Guid.NewGuid());
        assignment.GenerateDemandForTest(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        
        settlement.Allocate(assignment.Demands, new FifoAllocationStrategy());
        settlement.CompleteSettlement("RCPT-001", DateOnly.FromDateTime(DateTime.UtcNow));
        settlement.MarkPostingPending();
        settlement.MarkPosted();

        var action = () => settlement.Allocate(assignment.Demands, new FifoAllocationStrategy());
        action.Should().Throw<DomainException>().WithMessage("*Cannot allocate from state Posted*");
    }

    [Fact]
    public void StateMachine_InvalidTransition_ShouldThrow()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var settlement = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        settlement.ValidateSettlement(); // Draft -> Validated
        
        // Cannot complete from Validated without Allocation
        var action = () => settlement.CompleteSettlement("RCPT-001", DateOnly.FromDateTime(DateTime.UtcNow));
        action.Should().Throw<DomainException>().WithMessage("*Cannot complete settlement from state Validated*");
    }
}
