using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SchoolERP.Application.Exceptions;
using SchoolERP.Application.Interfaces;

namespace SchoolERP.Infrastructure.Persistence;

public class AccountingTransactionManager : IAccountingTransactionManager
{
    private readonly SchoolErpDbContext _dbContext;

    public AccountingTransactionManager(SchoolErpDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<IAccountingTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var efTransaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        return new AccountingTransaction(efTransaction);
    }
}

public class AccountingTransaction : IAccountingTransaction
{
    private readonly IDbContextTransaction _efTransaction;

    public AccountingTransaction(IDbContextTransaction efTransaction)
    {
        _efTransaction = efTransaction ?? throw new ArgumentNullException(nameof(efTransaction));
    }

    public async Task CommitAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _efTransaction.CommitAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new AccountingConcurrencyException("The accounting record changed after it was loaded. Reload and try again.", ex);
        }
    }

    public Task RollbackAsync(CancellationToken cancellationToken = default)
    {
        return _efTransaction.RollbackAsync(cancellationToken);
    }

    public void Dispose()
    {
        _efTransaction.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _efTransaction.DisposeAsync();
    }
}
