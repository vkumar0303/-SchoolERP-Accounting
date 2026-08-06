using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.FeeManagement.Commands;

public class AssignFeeStructureHandler : IRequestHandler<AssignFeeStructureCommand, Guid>
{
    private readonly IFeeManagementDbContext _dbContext;

    public AssignFeeStructureHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(AssignFeeStructureCommand request, CancellationToken cancellationToken)
    {
        // 1. Validate inputs (could also be done via FluentValidation)
        if (request.OrganizationId == Guid.Empty) throw new ArgumentException("OrganizationId is required.");
        if (request.AcademicSessionId == Guid.Empty) throw new ArgumentException("AcademicSessionId is required.");
        if (request.StudentId == Guid.Empty) throw new ArgumentException("StudentId is required.");
        if (request.FeeStructureId == Guid.Empty) throw new ArgumentException("FeeStructureId is required.");

        // 2. Validate Session and Structure exist
        var session = await _dbContext.GetAcademicSessionAsync(request.AcademicSessionId, cancellationToken);
        if (session == null) throw new DomainException("Academic Session not found.");
        
        var structure = await _dbContext.GetFeeStructureAsync(request.FeeStructureId, cancellationToken);
        if (structure == null) throw new DomainException("Fee Structure not found.");

        // Uniqueness checks should be handled at DB level using Unique Index (OrganizationId, AcademicSessionId, StudentId)
        // for active assignments.

        // 3. Create Assignment
        var assignment = new StudentFeeAssignment(
            request.OrganizationId,
            request.AcademicSessionId,
            request.StudentId,
            request.FeeStructureId);

        _dbContext.AddStudentFeeAssignment(assignment);

        // 4. Save Changes
        await _dbContext.SaveChangesAsync(cancellationToken);

        return assignment.Id;
    }
}
