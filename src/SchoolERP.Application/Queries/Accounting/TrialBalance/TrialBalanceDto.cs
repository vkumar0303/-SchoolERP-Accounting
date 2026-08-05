using System;
using System.Collections.Generic;

namespace SchoolERP.Application.Queries.Accounting.TrialBalance;

public record TrialBalanceDto
{
    public Guid OrganizationId { get; init; }
    public Guid FinancialYearId { get; init; }
    public DateOnly FromDate { get; init; }
    public DateOnly ToDate { get; init; }
    public Guid? BranchId { get; init; }

    public IReadOnlyList<TrialBalanceRowDto> Rows { get; init; } = Array.Empty<TrialBalanceRowDto>();

    public decimal TotalOpeningDebits { get; init; }
    public decimal TotalOpeningCredits { get; init; }

    public decimal TotalPeriodDebits { get; init; }
    public decimal TotalPeriodCredits { get; init; }

    public decimal TotalClosingDebits { get; init; }
    public decimal TotalClosingCredits { get; init; }

    public bool IsOpeningBalanced { get; init; }
    public bool IsPeriodBalanced { get; init; }
    public bool IsClosingBalanced { get; init; }
    public bool IsBalanced { get; init; }
}
