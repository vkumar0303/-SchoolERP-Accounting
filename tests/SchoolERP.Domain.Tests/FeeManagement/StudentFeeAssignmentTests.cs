using System;
using System.Linq;
using FluentAssertions;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Domain.Tests.FeeManagement;

[Trait("Category", "FeeDomain")]
public class StudentFeeAssignmentTests
{
    private readonly Guid _orgId = Guid.NewGuid();
    private readonly Guid _sessionId = Guid.NewGuid();
    private readonly Guid _studentId = Guid.NewGuid();
    private readonly Guid _structureId = Guid.NewGuid();

    [Fact]
    public void Constructor_Valid_ShouldCreateAssignment()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        
        assignment.OrganizationId.Should().Be(_orgId);
        assignment.AcademicSessionId.Should().Be(_sessionId);
        assignment.StudentId.Should().Be(_studentId);
        assignment.FeeStructureId.Should().Be(_structureId);
        assignment.Demands.Should().BeEmpty();
        assignment.AdvanceBalance.Should().Be(0);
    }

    [Fact]
    public void GenerateDemand_Valid_ShouldCreateGeneratedDemand()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        var instId = Guid.NewGuid();

        assignment.GenerateDemand(instId, new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));

        assignment.Demands.Should().HaveCount(1);
        var demand = assignment.Demands.First();
        demand.InstallmentId.Should().Be(instId);
        demand.BaseAmount.Should().Be(new Money(1000m));
        demand.AmountPaid.Should().Be(new Money(0m));
        demand.Status.Should().Be(FeeDemandStatus.Generated);
        demand.GetOutstandingAmount().Should().Be(new Money(1000m));
    }

    [Fact]
    public void GenerateDemand_DuplicateInstallment_ShouldThrow()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        var instId = Guid.NewGuid();

        assignment.GenerateDemand(instId, new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        
        var action = () => assignment.GenerateDemand(instId, new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        action.Should().Throw<DomainException>().WithMessage("*active demand for this installment already exists*");
    }

    [Fact]
    public void AdvanceBalance_ShouldWorkCorrectly()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        
        assignment.RecordAdvance(500m);
        assignment.AdvanceBalance.Should().Be(500m);
        
        assignment.ConsumeAdvance(200m);
        assignment.AdvanceBalance.Should().Be(300m);

        var action = () => assignment.ConsumeAdvance(500m);
        action.Should().Throw<DomainException>().WithMessage("*Cannot consume more advance than is available*");
    }

    [Fact]
    public void Demand_AddAdjustment_Concession_ShouldReduceOutstanding()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        assignment.GenerateDemand(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        var demand = assignment.Demands.First();

        var concession = new Concession(demand.Id, new Money(200m), new DateOnly(2023, 6, 2), "Early bird", "Admin");
        demand.AddAdjustment(concession);

        demand.GetOutstandingAmount().Should().Be(new Money(800m));
        demand.GetTotalAmountDue().Should().Be(new Money(800m));
        demand.Status.Should().Be(FeeDemandStatus.Generated);
    }

    [Fact]
    public void Demand_AddAdjustment_ConcessionExceedingOutstanding_ShouldThrow()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        assignment.GenerateDemand(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        var demand = assignment.Demands.First();

        var concession = new Concession(demand.Id, new Money(1200m), new DateOnly(2023, 6, 2), "Oversized", "Admin");
        
        var action = () => demand.AddAdjustment(concession);
        action.Should().Throw<DomainException>().WithMessage("*cannot exceed the current outstanding amount*");
    }

    [Fact]
    public void Demand_AddAdjustment_LateFee_ShouldIncreaseOutstanding()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        assignment.GenerateDemand(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        var demand = assignment.Demands.First();

        var lateFee = new LateFee(demand.Id, new Money(50m), new DateOnly(2023, 6, 20), "Late");
        demand.AddAdjustment(lateFee);

        demand.GetOutstandingAmount().Should().Be(new Money(1050m));
    }

    [Fact]
    public void Demand_RecordPayment_ShouldUpdateStatus()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        assignment.GenerateDemand(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        var demand = assignment.Demands.First();

        demand.RecordPayment(new Money(400m));
        demand.AmountPaid.Should().Be(new Money(400m));
        demand.Status.Should().Be(FeeDemandStatus.PartiallyPaid);
        demand.GetOutstandingAmount().Should().Be(new Money(600m));

        demand.RecordPayment(new Money(600m));
        demand.AmountPaid.Should().Be(new Money(1000m));
        demand.Status.Should().Be(FeeDemandStatus.Paid);
        demand.GetOutstandingAmount().Should().Be(new Money(0m));
    }

    [Fact]
    public void Demand_Overpay_ShouldThrow()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        assignment.GenerateDemand(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        var demand = assignment.Demands.First();

        var action = () => demand.RecordPayment(new Money(1100m));
        action.Should().Throw<DomainException>().WithMessage("*Cannot pay more than the outstanding amount*");
    }

    [Fact]
    public void Demand_Cancel_ShouldPreventFurtherActions()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        assignment.GenerateDemand(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        var demand = assignment.Demands.First();

        demand.Cancel();
        demand.Status.Should().Be(FeeDemandStatus.Cancelled);

        var action = () => demand.RecordPayment(new Money(100m));
        action.Should().Throw<DomainException>().WithMessage("*Cannot pay a cancelled demand*");
    }

    [Fact]
    public void Demand_Cancel_AfterPayment_ShouldThrow()
    {
        var assignment = new StudentFeeAssignment(_orgId, _sessionId, _studentId, _structureId);
        assignment.GenerateDemand(Guid.NewGuid(), new DateOnly(2023, 6, 1), new DateOnly(2023, 6, 15), new Money(1000m));
        var demand = assignment.Demands.First();

        demand.RecordPayment(new Money(100m));
        
        var action = () => demand.Cancel();
        action.Should().Throw<DomainException>().WithMessage("*Cannot cancel a demand that has payments*");
    }
}
