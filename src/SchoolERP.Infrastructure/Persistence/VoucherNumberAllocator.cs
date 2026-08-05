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
        const int maxRetries = 30;
        int currentRetry = 0;

        while (true)
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<SchoolErpDbContext>();

            try
            {
                var sequence = await dbContext.VoucherNumberSequences
                    .FirstOrDefaultAsync(x => 
                        x.OrganizationId == organizationId &&
                        x.FinancialYearId == financialYearId &&
                        x.VoucherType == voucherType, 
                        cancellationToken);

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
                    
                await Task.Delay(Random.Shared.Next(1, 20), cancellationToken);
            }
            catch (DbUpdateException)
            {
                currentRetry++;
                if (currentRetry >= maxRetries)
                    throw new DomainException($"Failed to allocate voucher number after {maxRetries} concurrent attempts.");
                    
                await Task.Delay(Random.Shared.Next(1, 20), cancellationToken);
            }
        }
    }
}
