using System;
using System.Threading.Tasks;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.Finance.Interfaces;

public interface IReceiptNumberGenerator
{
    Task<string> GenerateAsync(Guid organizationId, Guid academicSessionId);
}
