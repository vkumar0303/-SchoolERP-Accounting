using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.DTOs;

namespace SchoolERP.Application.FeeManagement.Queries;

public interface IFeeSetupQueryService
{
    Task<List<FeeHeadDto>> GetFeeHeadsAsync(Guid organizationId, CancellationToken cancellationToken = default);
    Task<FeeHeadDto?> GetFeeHeadByIdAsync(Guid feeHeadId, CancellationToken cancellationToken = default);

    Task<List<AcademicSessionDto>> GetAcademicSessionsAsync(Guid organizationId, CancellationToken cancellationToken = default);
    Task<AcademicSessionDto?> GetAcademicSessionByIdAsync(Guid sessionId, CancellationToken cancellationToken = default);

    Task<List<FeeStructureDto>> GetFeeStructuresAsync(Guid organizationId, Guid sessionId, CancellationToken cancellationToken = default);
    Task<FeeStructureDto?> GetFeeStructureByIdAsync(Guid structureId, CancellationToken cancellationToken = default);
}
