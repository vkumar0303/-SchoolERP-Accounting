using System;
using System.Threading.Tasks;

namespace SchoolERP.Domain.Shared;

public record SequenceContext(Guid OrganizationId, Guid AcademicSessionId, Guid? BranchId = null);

public interface ISequenceGenerator<T>
{
    Task<string> GenerateNextAsync(SequenceContext context);
}
