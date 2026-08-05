using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SchoolERP.Application.Queries.Accounting.TrialBalance;

public interface ITrialBalanceReader
{
    Task<IReadOnlyList<TrialBalanceData>> ReadTrialBalanceAsync(
        GetTrialBalanceQuery query, 
        CancellationToken cancellationToken = default);
}
