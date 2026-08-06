using System;
using FluentAssertions;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;
using Xunit;

namespace SchoolERP.Domain.Tests.FeeManagement;

[Trait("Category", "FeeDomain")]
public class FeeHeadTests
{
    [Fact]
    public void Constructor_ValidInputs_ShouldCreateFeeHead()
    {
        var orgId = Guid.NewGuid();
        var head = new FeeHead(orgId, "TUI", "Tuition Fee", "Monthly Tuition", true, "INC-TUI");

        head.OrganizationId.Should().Be(orgId);
        head.Code.Should().Be("TUI");
        head.Name.Should().Be("Tuition Fee");
        head.Description.Should().Be("Monthly Tuition");
        head.IsRecurring.Should().BeTrue();
        head.IsActive.Should().BeTrue();
        head.AccountMappingCode.Should().Be("INC-TUI");
        head.Id.Should().NotBe(Guid.Empty);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_InvalidCode_ShouldThrow(string? code)
    {
        var action = () => new FeeHead(Guid.NewGuid(), code!, "Tuition", "Desc", true, "MAP");
        action.Should().Throw<DomainException>().WithMessage("*code cannot be blank*");
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Constructor_InvalidName_ShouldThrow(string? name)
    {
        var action = () => new FeeHead(Guid.NewGuid(), "TUI", name!, "Desc", true, "MAP");
        action.Should().Throw<DomainException>().WithMessage("*name cannot be blank*");
    }

    [Fact]
    public void Constructor_EmptyOrganization_ShouldThrow()
    {
        var action = () => new FeeHead(Guid.Empty, "TUI", "Tuition", "Desc", true, "MAP");
        action.Should().Throw<DomainException>().WithMessage("*OrganizationId cannot be empty*");
    }

    [Fact]
    public void Deactivate_ShouldSetIsActiveFalse()
    {
        var head = new FeeHead(Guid.NewGuid(), "TUI", "Tuition", "Desc", true, "MAP");
        head.IsActive.Should().BeTrue();

        head.Deactivate();

        head.IsActive.Should().BeFalse();
        head.UpdatedAt.Should().NotBeNull();
    }
}
