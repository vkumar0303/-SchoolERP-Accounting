using System;

namespace SchoolERP.Application.Queries.Accounting.TrialBalance;

public record GetTrialBalanceQuery(
    Guid OrganizationId,
    Guid FinancialYearId,
    DateOnly FromDate,
    DateOnly ToDate,
    Guid? BranchId = null,
    bool IncludeZeroBalanceAccounts = false
);
