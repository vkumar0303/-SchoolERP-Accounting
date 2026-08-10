using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Accounting.Commands.JournalEntry;
using SchoolERP.Application.Exceptions;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Accounting.Handlers.JournalEntry;

public class PostJournalEntryCommandHandler
{
    private readonly IAccountingDbContext _dbContext;
    private readonly IAccountingTransactionManager _transactionManager;

    public PostJournalEntryCommandHandler(
        IAccountingDbContext dbContext,
        IAccountingTransactionManager transactionManager)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _transactionManager = transactionManager ?? throw new ArgumentNullException(nameof(transactionManager));
    }

    public async Task HandleAsync(PostJournalEntryCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));
        if (string.IsNullOrWhiteSpace(command.UserId)) throw new ArgumentException("UserId is required.", nameof(command));

        if (await _dbContext.IsRequestProcessedAsync(command.RequestId, cancellationToken))
            return;

        _dbContext.AddProcessedCommand(new ProcessedCommand(command.RequestId, nameof(PostJournalEntryCommand), DateTimeOffset.UtcNow));

        await using var transaction = await _transactionManager.BeginTransactionAsync(cancellationToken);

        try
        {
            var journalEntry = await _dbContext.GetJournalEntryByIdAsync(command.JournalEntryId, cancellationToken);
            if (journalEntry == null)
                throw new InvalidOperationException($"JournalEntry {command.JournalEntryId} not found.");

            // Post via the aggregate root
            var ledgerPostings = journalEntry.Post(command.UserId, DateTimeOffset.UtcNow);

            // Persist the generated ledger postings
            _dbContext.AddLedgerPostings(ledgerPostings);

            // Audit log
            var auditLog = new AccountingAuditLog(
                entityName: "JournalEntry",
                entityId: journalEntry.Id.ToString(),
                actionType: "POSTED",
                oldValue: "Validated",
                newValue: "Posted",
                actor: command.UserId,
                timestamp: DateTimeOffset.UtcNow
            );
            _dbContext.AddAuditLog(auditLog);

            await _dbContext.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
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
