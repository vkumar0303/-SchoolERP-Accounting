using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Accounting.Commands;
using SchoolERP.Application.Exceptions;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.Accounting.Handlers;

public class AllocateVoucherNumberHandler
{
    private readonly IAccountingDbContext _dbContext;
    private readonly IVoucherNumberAllocator _allocator;

    public AllocateVoucherNumberHandler(
        IAccountingDbContext dbContext,
        IVoucherNumberAllocator allocator)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _allocator = allocator ?? throw new ArgumentNullException(nameof(allocator));
    }

    public async Task<string> HandleAsync(AllocateVoucherNumberCommand command, CancellationToken cancellationToken = default)
    {
        if (command.OrganizationId == Guid.Empty)
            throw new ArgumentException("OrganizationId is required.", nameof(command));

        if (command.FinancialYearId == Guid.Empty)
            throw new ArgumentException("FinancialYearId is required.", nameof(command));

        // Verify authoritative FinancialYear
        var fy = await _dbContext.GetFinancialYearAsync(command.FinancialYearId, cancellationToken);
        if (fy == null)
            throw new DomainException($"FinancialYear '{command.FinancialYearId}' not found.");

        if (fy.OrganizationId != command.OrganizationId)
            throw new DomainException("FinancialYear does not belong to the specified Organization.");

        if (fy.Status != FinancialYearStatus.Open)
            throw new DomainException("Voucher numbers can only be allocated for an Open FinancialYear.");

        // Request next number from allocation abstraction
        int nextNumber = await _allocator.AllocateNextNumberAsync(command.OrganizationId, command.FinancialYearId, command.VoucherType, cancellationToken);

        // Format the returned allocation using the authoritative formatter
        return VoucherNumberFormatter.Format(command.VoucherType, fy.Name, nextNumber);
    }
}
