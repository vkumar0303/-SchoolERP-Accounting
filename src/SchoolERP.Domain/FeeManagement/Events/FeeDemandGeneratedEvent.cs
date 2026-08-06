using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement.Events;

public class FeeDemandGeneratedEvent : IDomainEvent
{
    public Guid StudentFeeAssignmentId { get; }
    public Guid GeneratedByUserId { get; }
    public DateTimeOffset GeneratedOn { get; }

    public FeeDemandGeneratedEvent(Guid studentFeeAssignmentId, Guid generatedByUserId, DateTimeOffset generatedOn)
    {
        StudentFeeAssignmentId = studentFeeAssignmentId;
        GeneratedByUserId = generatedByUserId;
        GeneratedOn = generatedOn;
    }
}
