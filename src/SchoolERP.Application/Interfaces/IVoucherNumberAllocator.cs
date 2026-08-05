using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Interfaces;

public interface IVoucherNumberAllocator
{
    Task<int> AllocateNextNumberAsync(Guid organizationId, Guid financialYearId, VoucherType voucherType, CancellationToken cancellationToken = default);
}
