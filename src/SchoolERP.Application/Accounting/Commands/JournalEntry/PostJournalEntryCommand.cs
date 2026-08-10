using System;

namespace SchoolERP.Application.Accounting.Commands.JournalEntry;

public class PostJournalEntryCommand
{
    public string RequestId { get; set; } = Guid.NewGuid().ToString();
    public Guid JournalEntryId { get; set; }
    public string UserId { get; set; } = null!;
}
