using System;
using Xunit;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Tests.Accounting;

public class AccountingPeriodTests
{
    private readonly DateOnly _start = new DateOnly(2024, 4, 1);
    private readonly DateOnly _end = new DateOnly(2025, 3, 31);
    private readonly Guid _orgId = Guid.NewGuid();

    [Fact]
    public void AddPeriod_WithinBounds_Succeeds()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        var p = fy.AddPeriod("April", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        
        Assert.Single(fy.Periods);
        Assert.Equal("April", p.Name);
        Assert.Equal(AccountingPeriodStatus.Open, p.Status);
    }

    [Fact]
    public void AddPeriod_OutsideBounds_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        Assert.Throws<DomainException>(() => fy.AddPeriod("March", new DateOnly(2024, 3, 1), new DateOnly(2024, 3, 31)));
    }

    [Fact]
    public void AddPeriod_Overlapping_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        fy.AddPeriod("P1", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        Assert.Throws<DomainException>(() => fy.AddPeriod("P2", new DateOnly(2024, 4, 15), new DateOnly(2024, 5, 15)));
    }

    [Fact]
    public void AddPeriod_Adjacent_Succeeds()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        fy.AddPeriod("P1", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        fy.AddPeriod("P2", new DateOnly(2024, 5, 1), new DateOnly(2024, 5, 31));
        Assert.Equal(2, fy.Periods.Count);
    }

    [Fact]
    public void Lock_TransitionsToLocked()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        var p = fy.AddPeriod("P1", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        p.Lock();
        Assert.Equal(AccountingPeriodStatus.Locked, p.Status);
    }
    
    [Fact]
    public void Close_WhenLocked_TransitionsToClosed()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        var p = fy.AddPeriod("P1", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        p.Lock();
        p.Close();
        Assert.Equal(AccountingPeriodStatus.Closed, p.Status);
    }

    [Fact]
    public void Close_WhenOpen_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        var p = fy.AddPeriod("P1", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        Assert.Throws<DomainException>(() => p.Close());
    }

    [Fact]
    public void Lock_WhenLocked_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        var p = fy.AddPeriod("P1", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        p.Lock();
        Assert.Throws<DomainException>(() => p.Lock());
    }

    [Fact]
    public void Lock_WhenClosed_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        var p = fy.AddPeriod("P1", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        p.Lock();
        p.Close();
        Assert.Throws<DomainException>(() => p.Lock());
    }

    [Fact]
    public void Close_WhenClosed_ThrowsDomainException()
    {
        var fy = new FinancialYear(_orgId, "FY", _start, _end);
        var p = fy.AddPeriod("P1", new DateOnly(2024, 4, 1), new DateOnly(2024, 4, 30));
        p.Lock();
        p.Close();
        Assert.Throws<DomainException>(() => p.Close());
    }
}
