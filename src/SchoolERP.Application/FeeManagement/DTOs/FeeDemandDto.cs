using System;
using System.Collections.Generic;

namespace SchoolERP.Application.FeeManagement.DTOs;

public record FeeDemandDto(
    Guid Id,
    Guid StudentFeeAssignmentId,
    Guid InstallmentId,
    Guid AcademicSessionId,
    int FeeStructureVersion,
    DateOnly DemandDate,
    DateOnly DueDate,
    string? DemandNumber,
    DateTimeOffset? GeneratedOn,
    Guid? GeneratedByUserId,
    decimal BaseAmount,
    decimal AmountPaid,
    decimal OutstandingAmount,
    string Status);

public record StudentOutstandingSummaryDto(
    Guid StudentId,
    decimal TotalDemand,
    decimal TotalPaid,
    decimal AdvanceBalance,
    decimal TotalOutstanding,
    decimal TotalOverdue,
    DateOnly? NextDueDate);
