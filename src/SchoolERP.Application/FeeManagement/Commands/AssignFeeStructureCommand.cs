using System;
using MediatR;

namespace SchoolERP.Application.FeeManagement.Commands;

public record AssignFeeStructureCommand(
    Guid OrganizationId,
    Guid AcademicSessionId,
    Guid StudentId,
    Guid FeeStructureId) : IRequest<Guid>;
