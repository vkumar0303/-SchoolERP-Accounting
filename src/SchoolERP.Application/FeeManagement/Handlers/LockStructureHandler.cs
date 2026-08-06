using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.FeeManagement.Commands;

public class LockStructureHandler : IRequestHandler<LockStructureCommand>
{
    private readonly IFeeManagementDbContext _dbContext;

    public LockStructureHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(LockStructureCommand request, CancellationToken cancellationToken)
    {
        var assignment = await _dbContext.GetStudentFeeAssignmentAsync(request.StudentFeeAssignmentId, cancellationToken);
        if (assignment == null) throw new DomainException("Student Fee Assignment not found.");

        if (assignment.OrganizationId != request.OrganizationId)
            throw new DomainException("Organization mismatch.");

        assignment.LockStructure();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
