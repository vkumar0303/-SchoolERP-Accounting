using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Accounting.Commands.JournalEntry;
using SchoolERP.Application.Exceptions;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Accounting.Handlers.JournalEntry;

public class ReverseJournalEntryCommandHandler
{
    private readonly IAccountingDbContext _dbContext;
    private readonly IAccountingTransactionManager _transactionManager;

    public ReverseJournalEntryCommandHandler(
        IAccountingDbContext dbContext,
        IAccountingTransactionManager transactionManager)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _transactionManager = transactionManager ?? throw new ArgumentNullException(nameof(transactionManager));
    }

    public async Task<Guid> HandleAsync(ReverseJournalEntryCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));
        if (string.IsNullOrWhiteSpace(command.UserId)) throw new ArgumentException("UserId is required.", nameof(command));
        if (string.IsNullOrWhiteSpace(command.Description)) throw new ArgumentException("Description is required.", nameof(command));

        if (await _dbContext.IsRequestProcessedAsync(command.RequestId, cancellationToken))
            return Guid.Empty;

        _dbContext.AddProcessedCommand(new ProcessedCommand(command.RequestId, nameof(ReverseJournalEntryCommand), DateTimeOffset.UtcNow));

        await using var transaction = await _transactionManager.BeginTransactionAsync(cancellationToken);

        try
        {
            var originalJournal = await _dbContext.GetJournalEntryByIdAsync(command.OriginalJournalEntryId, cancellationToken);
            if (originalJournal == null)
                throw new InvalidOperationException($"Original JournalEntry {command.OriginalJournalEntryId} not found.");

            // Domain logic handles inversion and creates a new Draft journal
            var reversalJournal = originalJournal.CreateReversal(command.UserId, command.Description);

            _dbContext.AddJournalEntry(reversalJournal);
            
            originalJournal.MarkReversed(reversalJournal.Id, command.UserId, DateTimeOffset.UtcNow);

            var financialYear = await _dbContext.GetFinancialYearAsync(reversalJournal.FinancialYearId, cancellationToken);
            var accountingPeriod = await _dbContext.GetAccountingPeriodAsync(reversalJournal.AccountingPeriodId, cancellationToken);
            
            reversalJournal.Validate(financialYear!, accountingPeriod!);
            var ledgerPostings = reversalJournal.Post(command.UserId, DateTimeOffset.UtcNow);
            
            _dbContext.AddLedgerPostings(ledgerPostings);

            // Audit logs
            _dbContext.AddAuditLog(new AccountingAuditLog(
                entityName: "JournalEntry",
                entityId: command.OriginalJournalEntryId.ToString(),
                actionType: "REVERSED",
                oldValue: "Posted",
                newValue: "Reversed",
                actor: command.UserId,
                timestamp: DateTimeOffset.UtcNow
            ));

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            return reversalJournal.Id;
        }
        catch (AccountingConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
