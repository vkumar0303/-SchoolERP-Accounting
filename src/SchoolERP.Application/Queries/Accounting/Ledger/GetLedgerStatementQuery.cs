using System;

namespace SchoolERP.Application.Queries.Accounting.Ledger;

public record GetLedgerStatementQuery
{
    public Guid OrganizationId { get; init; }
    public Guid FinancialYearId { get; init; }
    public Guid LedgerAccountId { get; init; }
    public DateOnly FromDate { get; init; }
    public DateOnly ToDate { get; init; }
    public Guid? BranchId { get; init; }
}
