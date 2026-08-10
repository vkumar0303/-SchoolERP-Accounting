using System;

namespace SchoolERP.Application.Accounting.Queries.Ledger;

public class GetLedgerPostingsQuery
{
    public Guid AccountId { get; set; }
    public DateTimeOffset? StartDate { get; set; }
    public DateTimeOffset? EndDate { get; set; }
}
