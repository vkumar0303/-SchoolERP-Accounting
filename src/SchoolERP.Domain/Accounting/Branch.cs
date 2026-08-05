using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class Branch : Entity
{
    public Guid OrganizationId { get; private set; }
    public string Name { get; private set; }
    public string Code { get; private set; }

    public Branch(Guid organizationId, string name, string code)
    {
        if (organizationId == Guid.Empty)
            throw new DomainException("OrganizationId must not be empty.");

        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Branch name cannot be blank.");

        if (string.IsNullOrWhiteSpace(code))
            throw new DomainException("Branch code cannot be blank.");

        OrganizationId = organizationId;
        Name = name.Trim();
        Code = code.Trim();
    }
}
