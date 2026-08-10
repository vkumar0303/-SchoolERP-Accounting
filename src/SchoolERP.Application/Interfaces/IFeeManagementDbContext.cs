using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Finance;

namespace SchoolERP.Application.Interfaces;

public interface IFeeManagementDbContext
{
    Task<AcademicSession?> GetAcademicSessionAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FeeHead?> GetFeeHeadAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FeeStructure?> GetFeeStructureAsync(Guid id, CancellationToken cancellationToken = default);
    Task<StudentFeeAssignment?> GetStudentFeeAssignmentAsync(Guid id, CancellationToken cancellationToken = default);
    Task<FeeDemandNumberSequence?> GetFeeDemandNumberSequenceAsync(Guid organizationId, Guid academicSessionId, CancellationToken cancellationToken = default);
    Task<SchoolERP.Domain.Finance.FinancialSettlement?> GetFinancialSettlementAsync(Guid id, CancellationToken cancellationToken = default);

    Task<List<FeeDemand>> GetFeeDemandsByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken = default);
    Task<List<FeeDemand>> GetOutstandingDemandsForStudentAsync(Guid studentId, Guid academicSessionId, CancellationToken cancellationToken = default);
    
    void AddAcademicSession(AcademicSession session);
    void AddFeeHead(FeeHead feeHead);
    void AddFeeStructure(FeeStructure feeStructure);
    void AddStudentFeeAssignment(StudentFeeAssignment assignment);
    void AddFeeDemandNumberSequence(FeeDemandNumberSequence sequence);
    void AddFinancialSettlement(SchoolERP.Domain.Finance.FinancialSettlement settlement);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
