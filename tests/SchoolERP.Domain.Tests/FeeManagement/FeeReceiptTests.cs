using System;
using System.Collections.Generic;
using System.Linq;
using FluentAssertions;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Domain.Tests.FeeManagement;

[Trait("Category", "FeeDomain")]
public class FeeReceiptTests
{
    private readonly Guid _orgId = Guid.NewGuid();
    private readonly Guid _studentId = Guid.NewGuid();

    [Fact]
    public void Constructor_Valid_ShouldCreateReceipt()
    {
        var receipt = new FeeReceipt(_orgId, _studentId, "RCP-001", 1000m, PaymentMode.Cash, "", new DateOnly(2023, 6, 1));
        
        receipt.OrganizationId.Should().Be(_orgId);
        receipt.StudentId.Should().Be(_studentId);
        receipt.ReceiptNumber.Should().Be("RCP-001");
        receipt.TotalAmount.Should().Be(1000m);
        receipt.Mode.Should().Be(PaymentMode.Cash);
        receipt.Status.Should().Be(ReceiptStatus.Initiated);
        receipt.AdvanceGenerated.Should().Be(0);
        receipt.Allocations.Should().BeEmpty();
    }

    [Fact]
    public void Constructor_ZeroAmount_ShouldThrow()
    {
        var action = () => new FeeReceipt(_orgId, _studentId, "RCP-001", 0m, PaymentMode.Cash, "", new DateOnly(2023, 6, 1));
        action.Should().Throw<DomainException>().WithMessage("*TotalAmount must be greater than zero*");
    }

    [Fact]
    public void ProcessAllocation_Valid_ShouldUpdateDemandsAndReceiptStatus()
    {
        var receipt = new FeeReceipt(_orgId, _studentId, "RCP-001", 1000m, PaymentMode.Cash, "", new DateOnly(2023, 6, 1));
        var assignment = new StudentFeeAssignment(_orgId, Guid.NewGuid(), _studentId, Guid.NewGuid());
        assignment.GenerateDemandForTest(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1500m));
        var demand = assignment.Demands.First();

        var strategy = new DefaultReceiptAllocationStrategy();
        receipt.ProcessAllocation(new[] { demand }, strategy);

        receipt.Status.Should().Be(ReceiptStatus.Successful);
        receipt.Allocations.Should().HaveCount(1);
        receipt.Allocations.First().AllocatedAmount.Should().Be(1000m);
        receipt.AdvanceGenerated.Should().Be(0);

        demand.AmountPaid.Should().Be(new Money(1000m));
        demand.Status.Should().Be(FeeDemandStatus.PartiallyPaid);
    }

    [Fact]
    public void Reverse_Valid_ShouldReversePaymentsAndChangeStatus()
    {
        var receipt = new FeeReceipt(_orgId, _studentId, "RCP-001", 1000m, PaymentMode.Cash, "", new DateOnly(2023, 6, 1));
        var assignment = new StudentFeeAssignment(_orgId, Guid.NewGuid(), _studentId, Guid.NewGuid());
        assignment.GenerateDemandForTest(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        var demand = assignment.Demands.First();

        var strategy = new DefaultReceiptAllocationStrategy();
        receipt.ProcessAllocation(new[] { demand }, strategy);

        // Ensure applied
        demand.AmountPaid.Should().Be(new Money(1000m));
        demand.Status.Should().Be(FeeDemandStatus.Paid);

        // Reverse
        receipt.Reverse(new[] { demand });

        receipt.Status.Should().Be(ReceiptStatus.Reversed);
        demand.AmountPaid.Should().Be(new Money(0m));
        demand.Status.Should().Be(FeeDemandStatus.Generated);
    }

    [Fact]
    public void MarkPosted_SuccessfulReceipt_ShouldChangeToPosted()
    {
        var receipt = new FeeReceipt(_orgId, _studentId, "RCP-001", 1000m, PaymentMode.Cash, "", new DateOnly(2023, 6, 1));
        var assignment = new StudentFeeAssignment(_orgId, Guid.NewGuid(), _studentId, Guid.NewGuid());
        assignment.GenerateDemandForTest(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        
        receipt.ProcessAllocation(assignment.Demands, new DefaultReceiptAllocationStrategy());
        
        receipt.MarkPosted();
        receipt.Status.Should().Be(ReceiptStatus.Posted);
    }

    [Fact]
    public void ProcessAllocation_AlreadyPosted_ShouldThrow()
    {
        var receipt = new FeeReceipt(_orgId, _studentId, "RCP-001", 1000m, PaymentMode.Cash, "", new DateOnly(2023, 6, 1));
        var assignment = new StudentFeeAssignment(_orgId, Guid.NewGuid(), _studentId, Guid.NewGuid());
        assignment.GenerateDemandForTest(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        
        receipt.ProcessAllocation(assignment.Demands, new DefaultReceiptAllocationStrategy());
        receipt.MarkPosted();

        var action = () => receipt.ProcessAllocation(assignment.Demands, new DefaultReceiptAllocationStrategy());
        action.Should().Throw<DomainException>().WithMessage("*Can only allocate an Initiated or Pending receipt*");
    }
}
