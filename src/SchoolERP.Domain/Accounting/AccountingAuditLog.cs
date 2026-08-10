using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class AccountingAuditLog : Entity
{
    public string EntityName { get; private set; }
    public string EntityId { get; private set; }
    public string ActionType { get; private set; }
    public string? OldValue { get; private set; }
    public string? NewValue { get; private set; }
    public string Actor { get; private set; }
    public DateTimeOffset Timestamp { get; private set; }

    protected AccountingAuditLog() 
    { 
        EntityName = null!; 
        EntityId = null!; 
        ActionType = null!; 
        Actor = null!; 
    }

    public AccountingAuditLog(string entityName, string entityId, string actionType, string? oldValue, string? newValue, string actor, DateTimeOffset timestamp)
    {
        if (string.IsNullOrWhiteSpace(entityName)) throw new DomainException("EntityName is required for audit log.");
        if (string.IsNullOrWhiteSpace(entityId)) throw new DomainException("EntityId is required for audit log.");
        if (string.IsNullOrWhiteSpace(actionType)) throw new DomainException("ActionType is required for audit log.");
        if (string.IsNullOrWhiteSpace(actor)) throw new DomainException("Actor is required for audit log.");

        Id = Guid.NewGuid();
        EntityName = entityName;
        EntityId = entityId;
        ActionType = actionType;
        OldValue = oldValue;
        NewValue = newValue;
        Actor = actor;
        Timestamp = timestamp;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
