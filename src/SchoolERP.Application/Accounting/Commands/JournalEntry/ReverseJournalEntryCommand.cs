using System;

namespace SchoolERP.Application.Accounting.Commands.JournalEntry;

public class ReverseJournalEntryCommand
{
    public Guid OriginalJournalEntryId { get; set; }
    public string Description { get; set; } = null!;
    public string UserId { get; set; } = null!;
}
