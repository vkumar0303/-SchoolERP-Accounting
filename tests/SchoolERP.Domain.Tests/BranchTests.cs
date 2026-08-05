using System;
using Xunit;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Tests.Accounting;

public class BranchTests
{
    [Fact]
    public void Constructor_ValidInputs_CreatesBranch()
    {
        var orgId = Guid.NewGuid();
        var branch = new Branch(orgId, "North Branch", "NB01");
        
        Assert.Equal(orgId, branch.OrganizationId);
        Assert.Equal("North Branch", branch.Name);
        Assert.Equal("NB01", branch.Code);
    }

    [Fact]
    public void Constructor_EmptyOrganizationId_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => new Branch(Guid.Empty, "Name", "Code"));
    }

    [Fact]
    public void Constructor_BlankName_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => new Branch(Guid.NewGuid(), "  ", "Code"));
    }

    [Fact]
    public void Constructor_BlankCode_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => new Branch(Guid.NewGuid(), "Name", "  "));
    }
}
