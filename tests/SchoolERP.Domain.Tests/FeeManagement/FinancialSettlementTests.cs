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
    [Fact]
    public void CreateReversal_ValidPostedSettlement_ShouldCreateNegativeSettlement()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var original = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        original.ValidateSettlement();
        original.Allocate(new List<FeeDemand>(), new FifoAllocationStrategy());
        original.CompleteSettlement("RCPT-001", DateOnly.FromDateTime(DateTime.UtcNow));
        original.MarkPostingPending();
        original.MarkPosted();

        var negativePayment = new CashPayment(-1000m, DateTimeOffset.UtcNow);
        var reversal = FinancialSettlement.CreateReversal(original, Guid.NewGuid(), negativePayment, ReversalReason.CancellationRequest, Guid.NewGuid());

        reversal.IsReversal.Should().BeTrue();
        reversal.PaymentMethod.Amount.Should().Be(-1000m);
        reversal.OriginalSettlementId.Should().Be(original.Id);
        
        // original + reversal = 0
        (original.PaymentMethod.Amount + reversal.PaymentMethod.Amount).Should().Be(0m);
    }

    [Fact]
    public void CreateReversal_UnpostedSettlement_ShouldThrow()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var original = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        original.ValidateSettlement();

        var negativePayment = new CashPayment(-1000m, DateTimeOffset.UtcNow);
        var action = () => FinancialSettlement.CreateReversal(original, Guid.NewGuid(), negativePayment, ReversalReason.CancellationRequest, Guid.NewGuid());
        
        action.Should().Throw<DomainException>().WithMessage("*Only posted or archived settlements can be reversed.*");
    }

    [Fact]
    public void CreateReversal_AlreadyReversedSettlement_ShouldThrow()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var original = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        original.ValidateSettlement();
        original.Allocate(new List<FeeDemand>(), new FifoAllocationStrategy());
        original.CompleteSettlement("RCPT-001", DateOnly.FromDateTime(DateTime.UtcNow));
        original.MarkPostingPending();
        original.MarkPosted();

        // Mark it as reversed
        original.MarkReversed(ReversalReason.CancellationRequest, Guid.NewGuid());

        var negativePayment = new CashPayment(-1000m, DateTimeOffset.UtcNow);
        var action = () => FinancialSettlement.CreateReversal(original, Guid.NewGuid(), negativePayment, ReversalReason.CancellationRequest, Guid.NewGuid());
        
        action.Should().Throw<DomainException>().WithMessage("*Settlement already reversed*");
    }

    [Fact]
    public void CreateReversal_PositiveAmount_ShouldThrow()
    {
        var payment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var original = new FinancialSettlement(_orgId, _studentId, _sessionId, _requestId, SettlementType.FeePayment, payment, Guid.NewGuid());
        original.ValidateSettlement();
        original.Allocate(new List<FeeDemand>(), new FifoAllocationStrategy());
        original.CompleteSettlement("RCPT-001", DateOnly.FromDateTime(DateTime.UtcNow));
        original.MarkPostingPending();
        original.MarkPosted();

        var positivePayment = new CashPayment(1000m, DateTimeOffset.UtcNow);
        var action = () => FinancialSettlement.CreateReversal(original, Guid.NewGuid(), positivePayment, ReversalReason.CancellationRequest, Guid.NewGuid());
        
        action.Should().Throw<DomainException>().WithMessage("*Reversal payment method must have a negative amount.*");
    }
}
