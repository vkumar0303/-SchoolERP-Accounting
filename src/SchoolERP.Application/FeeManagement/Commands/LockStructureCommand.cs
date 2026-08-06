using System;
using MediatR;

namespace SchoolERP.Application.FeeManagement.Commands;

public record LockStructureCommand(
    Guid OrganizationId,
    Guid StudentFeeAssignmentId) : IRequest;
