using System;
using System.Collections.Generic;

namespace SchoolERP.Application.Accounting.Commands.JournalEntry;

public class CreateJournalEntryCommand
{
    public string RequestId { get; set; } = Guid.NewGuid().ToString();
    public Guid OrganizationId { get; set; }
    public Guid FinancialYearId { get; set; }
    public Guid AccountingPeriodId { get; set; }
    public DateOnly JournalDate { get; set; }
    public string SourceModule { get; set; } = null!;
    public string SourceReference { get; set; } = null!;
    public string Description { get; set; } = null!;
    public Guid? VoucherId { get; set; }
    
    public List<JournalEntryLineDto> Lines { get; set; } = new();

    public class JournalEntryLineDto
    {
        public Guid LedgerAccountId { get; set; }
        public string LineNarration { get; set; } = null!;
        public decimal Amount { get; set; }
        public Guid? CostCenterId { get; set; }
        public string? DimensionTags { get; set; }
    }
}
