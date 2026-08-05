using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class LedgerAccount : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid AccountGroupId { get; private set; }
    public string AccountCode { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public AccountType AccountType { get; private set; }
    public AccountNature AccountNature { get; private set; }
    public NormalBalance NormalBalance { get; private set; }
    public bool IsControlAccount { get; private set; }
    public bool AllowDirectPosting { get; private set; }
    public bool IsActive { get; private set; }

    internal LedgerAccount(Guid organizationId, Guid accountGroupId, string accountCode, string name, string? description, AccountType accountType, bool isControlAccount, bool allowDirectPosting, AccountNature accountNature)
    {
        if (organizationId == Guid.Empty)
            throw new DomainException("OrganizationId cannot be empty.");

        if (accountGroupId == Guid.Empty)
            throw new DomainException("AccountGroupId cannot be empty.");

        if (string.IsNullOrWhiteSpace(accountCode))
            throw new DomainException("AccountCode cannot be blank.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Name cannot be blank.");

        if (isControlAccount && allowDirectPosting)
            throw new DomainException("A control account cannot allow direct posting.");

        OrganizationId = organizationId;
        AccountGroupId = accountGroupId;
        AccountCode = accountCode.Trim();
        Name = name.Trim();
        Description = description?.Trim();
        AccountType = accountType;
        AccountNature = accountNature;
        NormalBalance = accountType.GetNormalBalance(accountNature);
        IsControlAccount = isControlAccount;
        AllowDirectPosting = allowDirectPosting;
        IsActive = true;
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
