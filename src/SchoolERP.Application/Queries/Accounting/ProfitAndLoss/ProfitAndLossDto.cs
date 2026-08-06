using System;

namespace SchoolERP.Application.Queries.Accounting.ProfitAndLoss;

public record ProfitAndLossDto
{
    public Guid OrganizationId { get; init; }
    public Guid FinancialYearId { get; init; }
    public Guid? BranchId { get; init; }
    public DateOnly FromDate { get; init; }
    public DateOnly ToDate { get; init; }

    public ProfitAndLossSectionDto Income { get; init; } = null!;
    public ProfitAndLossSectionDto Expense { get; init; } = null!;

    public decimal TotalIncome { get; init; }
    public decimal TotalExpense { get; init; }

    public ProfitAndLossResultType ResultType { get; init; }
    public decimal NetAmount { get; init; }
}
