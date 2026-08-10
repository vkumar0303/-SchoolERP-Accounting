using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Accounting.Commands.JournalEntry;
using SchoolERP.Application.Exceptions;
using SchoolERP.Application.Interfaces;

namespace SchoolERP.Application.Accounting.Handlers.JournalEntry;

public class ValidateJournalEntryCommandHandler
{
    private readonly IAccountingDbContext _dbContext;

    public ValidateJournalEntryCommandHandler(IAccountingDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task HandleAsync(ValidateJournalEntryCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var journalEntry = await _dbContext.GetJournalEntryByIdAsync(command.JournalEntryId, cancellationToken);
        if (journalEntry == null)
            throw new InvalidOperationException($"JournalEntry {command.JournalEntryId} not found.");

        var financialYear = await _dbContext.GetFinancialYearAsync(journalEntry.FinancialYearId, cancellationToken);
        if (financialYear == null)
            throw new InvalidOperationException($"FinancialYear {journalEntry.FinancialYearId} not found.");

        var accountingPeriod = await _dbContext.GetAccountingPeriodAsync(journalEntry.AccountingPeriodId, cancellationToken);
        if (accountingPeriod == null)
            throw new InvalidOperationException($"AccountingPeriod {journalEntry.AccountingPeriodId} not found.");

        journalEntry.Finalize(financialYear, accountingPeriod);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
