using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class AccountGroup : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid? ParentGroupId { get; private set; }
    public string Code { get; private set; }
    public string Name { get; private set; }
    public string? Description { get; private set; }
    public AccountType AccountType { get; private set; }
    public NormalBalance NormalBalance { get; private set; }
    public bool IsActive { get; private set; }

    internal AccountGroup(Guid organizationId, string code, string name, string? description, AccountType accountType, Guid? parentGroupId = null)
    {
        if (organizationId == Guid.Empty)
            throw new DomainException("OrganizationId cannot be empty.");

        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("AccountGroup Code cannot be blank.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("AccountGroup Name cannot be blank.");

        OrganizationId = organizationId;
        ParentGroupId = parentGroupId;
        Code = code.Trim();
        Name = name.Trim();
        Description = description?.Trim();
        AccountType = accountType;
        NormalBalance = accountType.GetNormalBalance();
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
