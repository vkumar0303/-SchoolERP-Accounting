using System.Threading;
using System.Threading.Tasks;

namespace SchoolERP.Application.Interfaces;

public interface IDomainEventDispatcher
{
    Task DispatchAsync<TEvent>(TEvent domainEvent, CancellationToken cancellationToken = default) where TEvent : class;
}
