using System;
using System.Threading;
using System.Threading.Tasks;

namespace SchoolERP.Application.Queries.Accounting.BalanceSheet;

public class GetBalanceSheetQueryHandler
{
    private readonly IBalanceSheetReader _reader;

    public GetBalanceSheetQueryHandler(IBalanceSheetReader reader)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
    }

    public async Task<BalanceSheetDto> Handle(GetBalanceSheetQuery request, CancellationToken cancellationToken)
    {
        if (request.OrganizationId == Guid.Empty)
            throw new ArgumentException("OrganizationId cannot be empty.", nameof(request.OrganizationId));
        if (request.FinancialYearId == Guid.Empty)
            throw new ArgumentException("FinancialYearId cannot be empty.", nameof(request.FinancialYearId));

        return await _reader.GetBalanceSheetAsync(request, cancellationToken);
    }
}
