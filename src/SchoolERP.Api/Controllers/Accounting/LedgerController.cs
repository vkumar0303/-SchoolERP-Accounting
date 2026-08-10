using Microsoft.AspNetCore.Mvc;
using SchoolERP.Application.Queries.Accounting.Ledger;
using System.Threading.Tasks;
using System.Threading;
using System;
using System.Collections.Generic;
using SchoolERP.Application.Accounting.Queries.Ledger;

namespace SchoolERP.Api.Controllers.Accounting;

[ApiController]
[Route("api/accounting/ledger")]
public class LedgerController : ControllerBase
{
    private readonly GetLedgerPostingsQueryHandler _getLedgerPostingsHandler;

    public LedgerController(GetLedgerPostingsQueryHandler getLedgerPostingsHandler)
    {
        _getLedgerPostingsHandler = getLedgerPostingsHandler;
    }

    [HttpGet("postings")]
    public async Task<IActionResult> GetPostings([FromQuery] Guid accountId, [FromQuery] DateTimeOffset? startDate, [FromQuery] DateTimeOffset? endDate, CancellationToken cancellationToken)
    {
        var query = new GetLedgerPostingsQuery
        {
            AccountId = accountId,
            StartDate = startDate,
            EndDate = endDate
        };

        var postings = await _getLedgerPostingsHandler.HandleAsync(query, cancellationToken);
        return Ok(postings);
    }
}
