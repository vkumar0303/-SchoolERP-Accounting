using System;
using Xunit;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Tests.Accounting;

public class FinancialYearTests
{
    private readonly Guid _orgId = Guid.NewGuid();
    private readonly DateOnly _start = new DateOnly(2024, 4, 1);
    private readonly DateOnly _end = new DateOnly(2025, 3, 31);

    [Fact]
    public void Constructor_ValidInputs_CreatesFinancialYear()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        
        Assert.Equal(_orgId, fy.OrganizationId);
        Assert.Equal("2024-25", fy.Name);
        Assert.Equal(FinancialYearStatus.Open, fy.Status);
    }

    [Fact]
    public void Constructor_EndDateBeforeStartDate_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => new FinancialYear(_orgId, "Test", _end, _start));
    }
    
    [Fact]
    public void Constructor_EndDateEqualsStartDate_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => new FinancialYear(_orgId, "Test", _start, _start));
    }

    [Fact]
    public void Constructor_EmptyOrganizationId_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => new FinancialYear(Guid.Empty, "Test", _start, _end));
    }

    [Fact]
    public void BeginClosing_WhenOpen_TransitionsToClosing()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        fy.BeginClosing();
        Assert.Equal(FinancialYearStatus.Closing, fy.Status);
    }

    [Fact]
    public void BeginClosing_WhenNotOpen_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        fy.BeginClosing();
        Assert.Throws<DomainException>(() => fy.BeginClosing());
    }

    [Fact]
    public void Close_WhenNotClosing_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        Assert.Throws<DomainException>(() => fy.Close());
    }

    [Fact]
    public void Close_WhenEmpty_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        fy.BeginClosing();
        Assert.Throws<DomainException>(() => fy.Close());
    }

    [Fact]
    public void Close_WhenPeriodsNotClosed_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        fy.AddPeriod("P1", _start, _start.AddMonths(1));
        fy.BeginClosing();
        
        Assert.Throws<DomainException>(() => fy.Close());
    }

    [Fact]
    public void Close_WhenPeriodsLocked_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        var p = fy.AddPeriod("P1", _start, _start.AddMonths(1));
        p.Lock();
        fy.BeginClosing();
        
        Assert.Throws<DomainException>(() => fy.Close());
    }

    [Fact]
    public void Close_WhenAllPeriodsClosed_TransitionsToClosed()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        var p = fy.AddPeriod("P1", _start, _start.AddMonths(1));
        p.Lock();
        p.Close();
        fy.BeginClosing();
        fy.Close();
        
        Assert.Equal(FinancialYearStatus.Closed, fy.Status);
    }

    [Fact]
    public void AddPeriod_WhileClosing_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        fy.BeginClosing();
        Assert.Throws<DomainException>(() => fy.AddPeriod("P1", _start, _start.AddMonths(1)));
    }

    [Fact]
    public void AddPeriod_WhileClosed_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "2024-25", _start, _end);
        var p = fy.AddPeriod("P1", _start, _start.AddMonths(1));
        p.Lock();
        p.Close();
        fy.BeginClosing();
        fy.Close();
        Assert.Throws<DomainException>(() => fy.AddPeriod("P2", _start.AddMonths(2), _start.AddMonths(3)));
    }
}
