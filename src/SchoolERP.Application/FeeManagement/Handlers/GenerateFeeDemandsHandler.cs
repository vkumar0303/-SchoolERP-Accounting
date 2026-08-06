using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.FeeManagement.Commands;

public class GenerateFeeDemandsHandler : IRequestHandler<GenerateFeeDemandsCommand>
{
    private readonly IFeeManagementDbContext _dbContext;
    private readonly IFeeDemandNumberGenerator _generator;

    public GenerateFeeDemandsHandler(
        IFeeManagementDbContext dbContext,
        IFeeDemandNumberGenerator generator)
    {
        _dbContext = dbContext;
        _generator = generator;
    }

    public async Task Handle(GenerateFeeDemandsCommand request, CancellationToken cancellationToken)
    {
        var assignment = await _dbContext.GetStudentFeeAssignmentAsync(request.StudentFeeAssignmentId, cancellationToken);
        if (assignment == null) throw new DomainException("Student Fee Assignment not found.");

        if (assignment.OrganizationId != request.OrganizationId)
            throw new DomainException("Organization mismatch.");

        var feeStructure = await _dbContext.GetFeeStructureAsync(assignment.FeeStructureId, cancellationToken);
        if (feeStructure == null) throw new DomainException("Fee Structure not found.");

        var session = await _dbContext.GetAcademicSessionAsync(assignment.AcademicSessionId, cancellationToken);
        if (session == null) throw new DomainException("Academic Session not found.");

        // We need to determine how many sequence numbers we need.
        // For simplicity in optimistic concurrency, we allocate a block of sequence numbers.
        // Since we are inside a request, we fetch the sequence, update it, and save it.
        var sequence = await _dbContext.GetFeeDemandNumberSequenceAsync(request.OrganizationId, assignment.AcademicSessionId, cancellationToken);
        if (sequence == null)
        {
            sequence = new FeeDemandNumberSequence(request.OrganizationId, assignment.AcademicSessionId);
            _dbContext.AddFeeDemandNumberSequence(sequence);
        }

        // We might need to retry this entire handler if EF throws a DbUpdateConcurrencyException.
        // However, standard EF optimistic concurrency will bubble up and caller (or pipeline) can retry.
        
        // Find how many installments are pending generation
        int pendingInstallments = 0;
        foreach (var installment in feeStructure.Installments)
        {
            // Simple check (actual check is idempotent inside GenerateFeeDemands)
            pendingInstallments++; 
        }

        long startSequence = sequence.LastNumber + 1;
        
        for (int i = 0; i < pendingInstallments; i++)
        {
            sequence.AllocateNextNumber();
        }

        assignment.GenerateFeeDemands(
            feeStructure,
            _generator,
            request.OrganizationCode,
            session.Name,
            startSequence,
            request.GeneratedByUserId);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
