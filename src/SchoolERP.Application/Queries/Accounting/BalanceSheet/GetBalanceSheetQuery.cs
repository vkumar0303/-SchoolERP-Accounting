using System;

namespace SchoolERP.Application.Queries.Accounting.BalanceSheet;

public record GetBalanceSheetQuery(
    Guid OrganizationId,
    Guid FinancialYearId,
    DateOnly AsOfDate,
    Guid? BranchId = null,
    bool IncludeZeroBalanceAccounts = false);
