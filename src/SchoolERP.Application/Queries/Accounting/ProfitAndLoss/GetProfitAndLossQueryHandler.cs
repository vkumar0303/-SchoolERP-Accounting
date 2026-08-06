using System;
using System.Threading;
using System.Threading.Tasks;

namespace SchoolERP.Application.Queries.Accounting.ProfitAndLoss;

public class GetProfitAndLossQueryHandler
{
    private readonly IProfitAndLossReader _reader;

    public GetProfitAndLossQueryHandler(IProfitAndLossReader reader)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
    }

    public async Task<ProfitAndLossDto> Handle(GetProfitAndLossQuery request, CancellationToken cancellationToken)
    {
        if (request.OrganizationId == Guid.Empty)
            throw new ArgumentException("OrganizationId cannot be empty.", nameof(request.OrganizationId));
        if (request.FinancialYearId == Guid.Empty)
            throw new ArgumentException("FinancialYearId cannot be empty.", nameof(request.FinancialYearId));
        if (request.FromDate > request.ToDate)
            throw new ArgumentException("FromDate cannot be later than ToDate.", nameof(request.FromDate));

        return await _reader.GetProfitAndLossAsync(request, cancellationToken);
    }
}
