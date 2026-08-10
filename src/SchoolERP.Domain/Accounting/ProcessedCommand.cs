using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class ProcessedCommand : Entity
{
    public string RequestId { get; private set; }
    public string CommandName { get; private set; }
    public DateTimeOffset ProcessedAt { get; private set; }
    public string Module { get; set; } = string.Empty;

    private ProcessedCommand() { RequestId = null!; CommandName = null!; }

    public ProcessedCommand(string requestId, string commandName, DateTimeOffset processedAt)
    {
        if (string.IsNullOrWhiteSpace(requestId))
            throw new DomainException("RequestId cannot be empty.");
            
        Id = Guid.NewGuid();
        RequestId = requestId.Trim();
        CommandName = commandName;
        ProcessedAt = processedAt;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
