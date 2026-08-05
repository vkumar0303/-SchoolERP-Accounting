using System;
using System.Threading;
using System.Threading.Tasks;

namespace SchoolERP.Application.Interfaces;

public interface IAccountingTransactionManager
{
    Task<IAccountingTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}

public interface IAccountingTransaction : IAsyncDisposable, IDisposable
{
    Task CommitAsync(CancellationToken cancellationToken = default);
    Task RollbackAsync(CancellationToken cancellationToken = default);
}
