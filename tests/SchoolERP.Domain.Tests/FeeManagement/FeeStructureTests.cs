using System;
using System.Linq;
using FluentAssertions;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Domain.Tests.FeeManagement;

[Trait("Category", "FeeDomain")]
public class FeeStructureTests
{
    private readonly Guid _orgId = Guid.NewGuid();
    private readonly Guid _sessionId = Guid.NewGuid();

    [Fact]
    public void Constructor_ValidInputs_ShouldCreateStructure()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10 General", "Yearly Fees");
        
        structure.OrganizationId.Should().Be(_orgId);
        structure.AcademicSessionId.Should().Be(_sessionId);
        structure.Name.Should().Be("Grade 10 General");
        structure.IsActive.Should().BeFalse();
        structure.Items.Should().BeEmpty();
        structure.Installments.Should().BeEmpty();
    }

    [Fact]
    public void AddFeeHead_ValidHead_ShouldAddItem()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        var headId = Guid.NewGuid();

        structure.AddFeeHead(headId, 15000m);

        structure.Items.Should().HaveCount(1);
        structure.Items.First().FeeHeadId.Should().Be(headId);
        structure.Items.First().Amount.Should().Be(15000m);
    }

    [Fact]
    public void AddFeeHead_DuplicateHead_ShouldThrow()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        var headId = Guid.NewGuid();
        structure.AddFeeHead(headId, 15000m);

        var action = () => structure.AddFeeHead(headId, 5000m);
        action.Should().Throw<DomainException>().WithMessage("*already added*");
    }

    [Fact]
    public void AddFeeHead_ZeroAmount_ShouldThrow()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        var headId = Guid.NewGuid();

        var action = () => structure.AddFeeHead(headId, 0m);
        action.Should().Throw<DomainException>().WithMessage("*Amount must be greater than zero*");
    }

    [Fact]
    public void AddInstallment_Valid_ShouldAdd()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        structure.AddInstallment("Term 1", new DateOnly(2023, 6, 1), 10, 1);

        structure.Installments.Should().HaveCount(1);
        structure.Installments.First().Sequence.Should().Be(1);
    }

    [Fact]
    public void AddInstallment_DuplicateSequence_ShouldThrow()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        structure.AddInstallment("Term 1", new DateOnly(2023, 6, 1), 10, 1);
        
        var action = () => structure.AddInstallment("Term 2", new DateOnly(2023, 9, 1), 10, 1);
        action.Should().Throw<DomainException>().WithMessage("*sequence already exists*");
    }

    [Fact]
    public void AddInstallment_NonIncreasingDates_ShouldThrow()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        structure.AddInstallment("Term 1", new DateOnly(2023, 6, 1), 10, 1);
        
        var action = () => structure.AddInstallment("Term 2", new DateOnly(2023, 5, 1), 10, 2);
        action.Should().Throw<DomainException>().WithMessage("*strictly increasing*");
    }

    [Fact]
    public void Activate_WithNoHeads_ShouldThrow()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        structure.AddInstallment("Term 1", new DateOnly(2023, 6, 1), 10, 1);

        var action = () => structure.Activate();
        action.Should().Throw<DomainException>().WithMessage("*must contain at least one FeeHead*");
    }

    [Fact]
    public void Activate_WithNoInstallments_ShouldThrow()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        structure.AddFeeHead(Guid.NewGuid(), 1000m);

        var action = () => structure.Activate();
        action.Should().Throw<DomainException>().WithMessage("*must contain at least one Installment*");
    }

    [Fact]
    public void Activate_Valid_ShouldSetActive()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        structure.AddFeeHead(Guid.NewGuid(), 1000m);
        structure.AddInstallment("Term 1", new DateOnly(2023, 6, 1), 10, 1);

        structure.Activate();
        structure.IsActive.Should().BeTrue();
    }

    [Fact]
    public void AddFeeHead_AfterActivation_ShouldThrow()
    {
        var structure = new FeeStructure(_orgId, _sessionId, "Grade 10", "");
        structure.AddFeeHead(Guid.NewGuid(), 1000m);
        structure.AddInstallment("Term 1", new DateOnly(2023, 6, 1), 10, 1);
        structure.Activate();

        var action = () => structure.AddFeeHead(Guid.NewGuid(), 500m);
        action.Should().Throw<DomainException>().WithMessage("*Cannot modify*");
    }
}
