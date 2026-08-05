using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Infrastructure.Persistence;

public class VoucherNumberAllocator : IVoucherNumberAllocator
{
    private readonly IServiceProvider _serviceProvider;

    public VoucherNumberAllocator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider ?? throw new ArgumentNullException(nameof(serviceProvider));
    }

    public async Task<int> AllocateNextNumberAsync(Guid organizationId, Guid financialYearId, VoucherType voucherType, CancellationToken cancellationToken = default)
    {
        const int maxRetries = 5;
        int currentRetry = 0;

        while (currentRetry < maxRetries)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<SchoolErpDbContext>();
            VoucherNumberSequence? sequence = null;

            try
            {
                sequence = await dbContext.VoucherNumberSequences
                    .SingleOrDefaultAsync(x => x.OrganizationId == organizationId &&
                                               x.FinancialYearId == financialYearId &&
                                               x.VoucherType == voucherType, cancellationToken);

                if (sequence == null)
                {
                    sequence = new VoucherNumberSequence(organizationId, financialYearId, voucherType);
                    dbContext.VoucherNumberSequences.Add(sequence);
                }

                int nextNumber = sequence.AllocateNextNumber();

                await dbContext.SaveChangesAsync(cancellationToken);
                return nextNumber;
            }
            catch (Exception ex) when (ex is DbUpdateConcurrencyException || ex is SchoolERP.Application.Exceptions.AccountingConcurrencyException)
            {
                currentRetry++;
                if (currentRetry >= maxRetries)
                    throw new DomainException($"Failed to allocate voucher number after {maxRetries} concurrent attempts.");
            }
            catch (DbUpdateException)
            {
                // Unique constraint violation on the first-row race
                if (sequence != null && sequence.Id != Guid.Empty && dbContext.Entry(sequence).State == EntityState.Added)
                {
                    currentRetry++;
                    if (currentRetry >= maxRetries)
                        throw new DomainException($"Failed to allocate initial voucher number sequence after {maxRetries} concurrent attempts.");
                }
                else
                {
                    throw;
                }
            }
        }

        throw new DomainException("Allocation failed.");
    }
}
