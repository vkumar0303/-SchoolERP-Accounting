using System.Threading;
using System.Threading.Tasks;

namespace SchoolERP.Application.Queries.Accounting.Ledger;

public interface ILedgerStatementReader
{
    Task<LedgerStatementData> ReadStatementAsync(GetLedgerStatementQuery query, CancellationToken cancellationToken = default);
}
