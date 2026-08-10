using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Accounting.Queries.Ledger;

// Assuming there's some IReadDbContext, but using IAccountingDbContext which might need a DbSet for querying
// Or we can just use the underlying EF Core DbContext. For now, assuming IAccountingDbContext has IQueryable<LedgerPosting> LedgerPostings
public class GetLedgerPostingsQueryHandler
{
    private readonly IAccountingDbContext _dbContext;

    public GetLedgerPostingsQueryHandler(IAccountingDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<List<LedgerPostingDto>> HandleAsync(GetLedgerPostingsQuery query, CancellationToken cancellationToken = default)
    {
        if (query == null) throw new ArgumentNullException(nameof(query));

        var postings = await _dbContext.GetLedgerPostingsAsync(query.AccountId, query.StartDate, query.EndDate, cancellationToken);

        return postings.Select(lp => new LedgerPostingDto
        {
            Id = lp.Id,
            JournalEntryId = lp.JournalEntryId,
            AccountId = lp.AccountId,
            Amount = lp.Amount,
            PostingDate = lp.PostingDate
        }).ToList();
    }
}

public class LedgerPostingDto
{
    public Guid Id { get; set; }
    public Guid JournalEntryId { get; set; }
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTimeOffset PostingDate { get; set; }
}
