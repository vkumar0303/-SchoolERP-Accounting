using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class AcademicSession : Entity
{
    public Guid OrganizationId { get; private set; }
    public string Name { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public AcademicSessionStatus Status { get; private set; }

    protected AcademicSession() { }

    public AcademicSession(Guid organizationId, string name, DateOnly startDate, DateOnly endDate)
    {
        if (organizationId == Guid.Empty) throw new DomainException("OrganizationId cannot be empty.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Session name cannot be empty.");
        if (startDate >= endDate) throw new DomainException("StartDate must be before EndDate.");

        OrganizationId = organizationId;
        Name = name.Trim();
        StartDate = startDate;
        EndDate = endDate;
        Status = AcademicSessionStatus.Draft;
    }

    public void Activate()
    {
        if (Status != AcademicSessionStatus.Draft)
            throw new DomainException("Only draft sessions can be activated.");

        Status = AcademicSessionStatus.Active;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Close()
    {
        if (Status != AcademicSessionStatus.Active)
            throw new DomainException("Only active sessions can be closed.");

        Status = AcademicSessionStatus.Closed;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Archive()
    {
        if (Status != AcademicSessionStatus.Closed)
            throw new DomainException("Only closed sessions can be archived.");

        Status = AcademicSessionStatus.Archived;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
