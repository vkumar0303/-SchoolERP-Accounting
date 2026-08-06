using System;

namespace SchoolERP.Application.Queries.Accounting.ProfitAndLoss;

public record GetProfitAndLossQuery(
    Guid OrganizationId,
    Guid FinancialYearId,
    DateOnly FromDate,
    DateOnly ToDate,
    Guid? BranchId = null,
    bool IncludeZeroActivityAccounts = false);
