using System;
using System.Collections.Generic;

namespace SchoolERP.Application.FeeManagement.DTOs;

public record StudentFeeAssignmentDto(
    Guid Id,
    Guid OrganizationId,
    Guid AcademicSessionId,
    Guid StudentId,
    Guid FeeStructureId,
    string Status,
    decimal AdvanceBalance,
    DateTimeOffset? LastGeneratedOn,
    Guid? GeneratedByUserId,
    int GenerationVersion);
