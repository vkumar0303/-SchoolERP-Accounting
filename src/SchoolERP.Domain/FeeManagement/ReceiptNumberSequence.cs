using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class ReceiptNumberSequence : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid AcademicSessionId { get; private set; }
    public int LastNumber { get; private set; }

    // Use a byte[] for EF Core Optimistic Concurrency
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public ReceiptNumberSequence(Guid organizationId, Guid academicSessionId)
    {
        if (organizationId == Guid.Empty)
            throw new DomainException("OrganizationId must not be empty.");

        if (academicSessionId == Guid.Empty)
            throw new DomainException("AcademicSessionId must not be empty.");

        OrganizationId = organizationId;
        AcademicSessionId = academicSessionId;
        LastNumber = 0;
    }

    // Required by EF Core
    protected ReceiptNumberSequence() { }

    public int AllocateNextNumber()
    {
        if (LastNumber >= 999999)
            throw new DomainException($"Receipt number sequence has reached the maximum allowed limit of 999999.");

        LastNumber++;
        UpdatedAt = DateTimeOffset.UtcNow;
        return LastNumber;
    }
}
