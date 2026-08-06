using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.FeeManagement.Commands;

public class CancelFeeDemandHandler : IRequestHandler<CancelFeeDemandCommand>
{
    private readonly IFeeManagementDbContext _dbContext;

    public CancelFeeDemandHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(CancelFeeDemandCommand request, CancellationToken cancellationToken)
    {
        var assignment = await _dbContext.GetStudentFeeAssignmentAsync(request.StudentFeeAssignmentId, cancellationToken);
        if (assignment == null) throw new DomainException("Student Fee Assignment not found.");

        if (assignment.OrganizationId != request.OrganizationId)
            throw new DomainException("Organization mismatch.");

        var demand = assignment.GetDemand(request.FeeDemandId);
        demand.Cancel();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
