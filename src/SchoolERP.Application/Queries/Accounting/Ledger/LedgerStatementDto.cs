using System;
using System.Collections.Generic;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Queries.Accounting.Ledger;

public record LedgerStatementDto
{
    public Guid LedgerAccountId { get; init; }
    public string AccountCode { get; init; } = string.Empty;
    public string AccountName { get; init; } = string.Empty;
    public string AccountType { get; init; } = string.Empty;
    public string NormalBalance { get; init; } = string.Empty;
    
    public Guid FinancialYearId { get; init; }
    public DateOnly FromDate { get; init; }
    public DateOnly ToDate { get; init; }
    public Guid? BranchId { get; init; }
    
    public AccountingBalanceDto OpeningBalance { get; init; } = default!;
    public decimal TotalDebits { get; init; }
    public decimal TotalCredits { get; init; }
    public AccountingBalanceDto ClosingBalance { get; init; } = default!;
    
    public IReadOnlyList<LedgerTransactionDto> Transactions { get; init; } = Array.Empty<LedgerTransactionDto>();
}
