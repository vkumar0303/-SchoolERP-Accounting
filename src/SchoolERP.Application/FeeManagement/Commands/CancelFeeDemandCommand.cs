using System;
using MediatR;

namespace SchoolERP.Application.FeeManagement.Commands;

public record CancelFeeDemandCommand(
    Guid OrganizationId,
    Guid StudentFeeAssignmentId,
    Guid FeeDemandId) : IRequest;
