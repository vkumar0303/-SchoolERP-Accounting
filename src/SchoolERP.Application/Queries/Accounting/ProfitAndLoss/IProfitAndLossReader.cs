using System.Threading;
using System.Threading.Tasks;

namespace SchoolERP.Application.Queries.Accounting.ProfitAndLoss;

public interface IProfitAndLossReader
{
    Task<ProfitAndLossDto> GetProfitAndLossAsync(GetProfitAndLossQuery query, CancellationToken cancellationToken);
}
