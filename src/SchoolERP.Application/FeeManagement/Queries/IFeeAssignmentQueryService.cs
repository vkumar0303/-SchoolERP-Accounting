using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.DTOs;

namespace SchoolERP.Application.FeeManagement.Queries;

public interface IFeeAssignmentQueryService
{
    Task<IEnumerable<StudentFeeAssignmentDto>> GetStudentAssignmentsAsync(Guid studentId);
    Task<IEnumerable<FeeDemandDto>> GetStudentFeeDemandsAsync(Guid studentId);
    Task<IEnumerable<FeeDemandDto>> GetOutstandingDemandsAsync(Guid studentId);
    Task<StudentOutstandingSummaryDto> GetStudentOutstandingSummaryAsync(Guid studentId);
}
