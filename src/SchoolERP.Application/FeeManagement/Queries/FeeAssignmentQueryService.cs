using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using SchoolERP.Application.FeeManagement.DTOs;

namespace SchoolERP.Application.FeeManagement.Queries;

public class FeeAssignmentQueryService : IFeeAssignmentQueryService
{
    private readonly IDbConnection _dbConnection;

    public FeeAssignmentQueryService(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<IEnumerable<StudentFeeAssignmentDto>> GetStudentAssignmentsAsync(Guid studentId)
    {
        const string sql = @"
            SELECT 
                Id, OrganizationId, AcademicSessionId, StudentId, FeeStructureId,
                Status, AdvanceBalance, LastGeneratedOn, GeneratedByUserId, GenerationVersion
            FROM StudentFeeAssignments
            WHERE StudentId = @StudentId";

        return await _dbConnection.QueryAsync<StudentFeeAssignmentDto>(sql, new { StudentId = studentId });
    }

    public async Task<IEnumerable<FeeDemandDto>> GetStudentFeeDemandsAsync(Guid studentId)
    {
        const string sql = @"
            SELECT 
                d.Id, d.StudentFeeAssignmentId, d.InstallmentId, d.AcademicSessionId,
                d.FeeStructureVersion, d.DemandDate, d.DueDate, d.DemandNumber,
                d.GeneratedOn, d.GeneratedByUserId, d.BaseAmount, d.AmountPaid,
                (d.BaseAmount - d.AmountPaid) as OutstandingAmount, d.Status
            FROM FeeDemands d
            INNER JOIN StudentFeeAssignments a ON d.StudentFeeAssignmentId = a.Id
            WHERE a.StudentId = @StudentId
            ORDER BY d.DueDate ASC";

        return await _dbConnection.QueryAsync<FeeDemandDto>(sql, new { StudentId = studentId });
    }

    public async Task<IEnumerable<FeeDemandDto>> GetOutstandingDemandsAsync(Guid studentId)
    {
        const string sql = @"
            SELECT 
                d.Id, d.StudentFeeAssignmentId, d.InstallmentId, d.AcademicSessionId,
                d.FeeStructureVersion, d.DemandDate, d.DueDate, d.DemandNumber,
                d.GeneratedOn, d.GeneratedByUserId, d.BaseAmount, d.AmountPaid,
                (d.BaseAmount - d.AmountPaid) as OutstandingAmount, d.Status
            FROM FeeDemands d
            INNER JOIN StudentFeeAssignments a ON d.StudentFeeAssignmentId = a.Id
            WHERE a.StudentId = @StudentId AND d.Status IN ('Generated', 'PartiallyPaid', 'Overdue')
            ORDER BY d.DueDate ASC";

        return await _dbConnection.QueryAsync<FeeDemandDto>(sql, new { StudentId = studentId });
    }

    public async Task<StudentOutstandingSummaryDto> GetStudentOutstandingSummaryAsync(Guid studentId)
    {
        const string sql = @"
            SELECT 
                COALESCE(SUM(d.BaseAmount), 0) as TotalDemand,
                COALESCE(SUM(d.AmountPaid), 0) as TotalPaid,
                (SELECT COALESCE(SUM(AdvanceBalance), 0) FROM StudentFeeAssignments WHERE StudentId = @StudentId) as AdvanceBalance,
                COALESCE(SUM(CASE WHEN d.Status IN ('Generated', 'PartiallyPaid', 'Overdue') THEN (d.BaseAmount - d.AmountPaid) ELSE 0 END), 0) as TotalOutstanding,
                COALESCE(SUM(CASE WHEN d.DueDate < GETDATE() AND d.Status IN ('Generated', 'PartiallyPaid', 'Overdue') THEN (d.BaseAmount - d.AmountPaid) ELSE 0 END), 0) as TotalOverdue,
                MIN(CASE WHEN d.Status IN ('Generated', 'PartiallyPaid', 'Overdue') THEN d.DueDate ELSE NULL END) as NextDueDate
            FROM FeeDemands d
            INNER JOIN StudentFeeAssignments a ON d.StudentFeeAssignmentId = a.Id
            WHERE a.StudentId = @StudentId AND d.Status != 'Cancelled'";

        var result = await _dbConnection.QuerySingleOrDefaultAsync<dynamic>(sql, new { StudentId = studentId });

        if (result == null)
        {
            return new StudentOutstandingSummaryDto(studentId, 0, 0, 0, 0, 0, null);
        }
        
        DateOnly? nextDueDate = null;
        if (result.NextDueDate != null)
        {
            if (result.NextDueDate is DateTime dt)
                nextDueDate = DateOnly.FromDateTime(dt);
            else if (result.NextDueDate is DateOnly dateOnly)
                nextDueDate = dateOnly;
            else if (result.NextDueDate is string strDate)
                nextDueDate = DateOnly.Parse(strDate);
        }

        return new StudentOutstandingSummaryDto(
            studentId,
            (decimal)result.TotalDemand,
            (decimal)result.TotalPaid,
            (decimal)result.AdvanceBalance,
            (decimal)result.TotalOutstanding,
            (decimal)result.TotalOverdue,
            nextDueDate
        );
    }
}
