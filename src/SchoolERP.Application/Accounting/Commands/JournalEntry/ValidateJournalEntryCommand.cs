using System;

namespace SchoolERP.Application.Accounting.Commands.JournalEntry;

public class ValidateJournalEntryCommand
{
    public string RequestId { get; set; } = Guid.NewGuid().ToString();
    public Guid JournalEntryId { get; set; }
}
