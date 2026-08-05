using System;

namespace SchoolERP.Application.Accounting.Commands;

public class ReverseVoucherCommand
{
    public Guid OriginalVoucherId { get; set; }
    public Guid TargetFinancialYearId { get; set; }
    public Guid TargetAccountingPeriodId { get; set; }
    public string ReversalVoucherNumber { get; set; } = string.Empty;
    public DateOnly ReversalDate { get; set; }
    public string UserId { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}
