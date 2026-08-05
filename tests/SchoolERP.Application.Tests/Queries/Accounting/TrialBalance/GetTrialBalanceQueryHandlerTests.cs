using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Queries.Accounting.Ledger;
using SchoolERP.Application.Queries.Accounting.TrialBalance;
using SchoolERP.Domain.Accounting;
using Xunit;

namespace SchoolERP.Application.Tests.Queries.Accounting.TrialBalance;

public class GetTrialBalanceQueryHandlerTests
{
    private class FakeTrialBalanceReader : ITrialBalanceReader
    {
        public List<TrialBalanceData> Data { get; set; } = new();
        public Task<IReadOnlyList<TrialBalanceData>> ReadTrialBalanceAsync(GetTrialBalanceQuery query, CancellationToken cancellationToken = default)
        {
            return Task.FromResult<IReadOnlyList<TrialBalanceData>>(Data);
        }
    }

    private readonly FakeTrialBalanceReader _reader;
    private readonly GetTrialBalanceQueryHandler _handler;

    public GetTrialBalanceQueryHandlerTests()
    {
        _reader = new FakeTrialBalanceReader();
        _handler = new GetTrialBalanceQueryHandler(_reader);
    }

    [Fact]
    public async Task Handle_WithEmptyOrganizationId_ThrowsArgumentException()
    {
        var query = new GetTrialBalanceQuery(Guid.Empty, Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        await Assert.ThrowsAsync<ArgumentException>(() => _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithEmptyFinancialYearId_ThrowsArgumentException()
    {
        var query = new GetTrialBalanceQuery(Guid.NewGuid(), Guid.Empty, new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        await Assert.ThrowsAsync<ArgumentException>(() => _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithInvalidDateRange_ThrowsArgumentException()
    {
        var query = new GetTrialBalanceQuery(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 12, 31), new DateOnly(2026, 1, 1));
        await Assert.ThrowsAsync<ArgumentException>(() => _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithZeroBalanceAccountAndIncludeFalse_ExcludesRow()
    {
        var query = new GetTrialBalanceQuery(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), IncludeZeroBalanceAccounts: false);
        _reader.Data = new List<TrialBalanceData>
        {
            new TrialBalanceData { LedgerAccountId = Guid.NewGuid(), OpeningSigned = 0, PeriodDebits = 0, PeriodCredits = 0 }
        };

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Empty(result.Rows);
        Assert.True(result.IsBalanced);
    }

    [Fact]
    public async Task Handle_WithZeroBalanceAccountAndIncludeTrue_IncludesRow()
    {
        var query = new GetTrialBalanceQuery(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), IncludeZeroBalanceAccounts: true);
        var ledgerId = Guid.NewGuid();
        _reader.Data = new List<TrialBalanceData>
        {
            new TrialBalanceData { LedgerAccountId = ledgerId, OpeningSigned = 0, PeriodDebits = 0, PeriodCredits = 0 }
        };

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Single(result.Rows);
        Assert.Equal(ledgerId, result.Rows[0].LedgerAccountId);
    }

    [Fact]
    public async Task Handle_CalculatesBalancesAndTotalsCorrectly()
    {
        var query = new GetTrialBalanceQuery(Guid.NewGuid(), Guid.NewGuid(), new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31));
        
        _reader.Data = new List<TrialBalanceData>
        {
            // Cash: Opening 1000 Dr, Debit 500, Credit 200 => Closing 1300 Dr
            new TrialBalanceData { LedgerAccountId = Guid.NewGuid(), AccountCode = "Cash", OpeningSigned = 1000, PeriodDebits = 500, PeriodCredits = 200 },
            // Income: Opening 1000 Cr, Debit 100, Credit 600 => Closing 1500 Cr
            new TrialBalanceData { LedgerAccountId = Guid.NewGuid(), AccountCode = "Income", OpeningSigned = -1000, PeriodDebits = 100, PeriodCredits = 600 },
            // Zero Net Period Movement, but Opening > 0
            new TrialBalanceData { LedgerAccountId = Guid.NewGuid(), AccountCode = "ZeroNet", OpeningSigned = 0, PeriodDebits = 200, PeriodCredits = 200 },
        };

        var result = await _handler.Handle(query, CancellationToken.None);

        Assert.Equal(3, result.Rows.Count);
        
        var cashRow = result.Rows.Single(r => r.AccountCode == "Cash");
        Assert.Equal(AccountingBalanceSide.Debit, cashRow.OpeningBalance.Side);
        Assert.Equal(1000, cashRow.OpeningBalance.Amount);
        Assert.Equal(500, cashRow.TotalDebits);
        Assert.Equal(200, cashRow.TotalCredits);
        Assert.Equal(AccountingBalanceSide.Debit, cashRow.ClosingBalance.Side);
        Assert.Equal(1300, cashRow.ClosingBalance.Amount);

        var incomeRow = result.Rows.Single(r => r.AccountCode == "Income");
        Assert.Equal(AccountingBalanceSide.Credit, incomeRow.OpeningBalance.Side);
        Assert.Equal(1000, incomeRow.OpeningBalance.Amount);
        Assert.Equal(100, incomeRow.TotalDebits);
        Assert.Equal(600, incomeRow.TotalCredits);
        Assert.Equal(AccountingBalanceSide.Credit, incomeRow.ClosingBalance.Side);
        Assert.Equal(1500, incomeRow.ClosingBalance.Amount);

        Assert.Equal(1000, result.TotalOpeningDebits);
        Assert.Equal(1000, result.TotalOpeningCredits);
        Assert.True(result.IsOpeningBalanced);

        Assert.Equal(800, result.TotalPeriodDebits);
        Assert.Equal(1000, result.TotalPeriodCredits);
        Assert.False(result.IsPeriodBalanced); // Deliberately unbalanced input for test purposes

        Assert.Equal(1300, result.TotalClosingDebits);
        Assert.Equal(1500, result.TotalClosingCredits);
        Assert.False(result.IsClosingBalanced);
        
        Assert.False(result.IsBalanced);
    }
}
