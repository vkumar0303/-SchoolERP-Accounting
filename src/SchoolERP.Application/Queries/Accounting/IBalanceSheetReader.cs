using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Queries.Accounting.BalanceSheet;

namespace SchoolERP.Application.Queries.Accounting;

public interface IBalanceSheetReader
{
    Task<BalanceSheetDto> GetBalanceSheetAsync(GetBalanceSheetQuery query, CancellationToken cancellationToken = default);
}
