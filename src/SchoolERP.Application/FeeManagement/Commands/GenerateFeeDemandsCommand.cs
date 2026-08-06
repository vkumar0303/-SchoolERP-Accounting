using System;
using MediatR;

namespace SchoolERP.Application.FeeManagement.Commands;

public record GenerateFeeDemandsCommand(
    Guid OrganizationId,
    string OrganizationCode,
    Guid StudentFeeAssignmentId,
    Guid GeneratedByUserId) : IRequest;
