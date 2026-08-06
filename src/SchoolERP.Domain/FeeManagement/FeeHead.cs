using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FeeHead : Entity
{
    public Guid OrganizationId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsRecurring { get; private set; }
    public bool IsActive { get; private set; }
    
    // External reference to an Accounting AccountType / Ledger
    public string AccountMappingCode { get; private set; }

    protected FeeHead() { } // EF Core

    public FeeHead(Guid organizationId, string code, string name, string description, bool isRecurring, string accountMappingCode)
    {
        if (organizationId == Guid.Empty) throw new DomainException("OrganizationId cannot be empty.");
        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("FeeHead code cannot be blank.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("FeeHead name cannot be blank.");

        OrganizationId = organizationId;
        Code = code.Trim();
        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        IsRecurring = isRecurring;
        IsActive = true;
        AccountMappingCode = accountMappingCode?.Trim() ?? string.Empty;
    }

    public void Deactivate()
    {
        IsActive = false;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Activate()
    {
        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
