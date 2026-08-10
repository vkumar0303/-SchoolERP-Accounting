using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Accounting.Commands.JournalEntry;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Accounting.Handlers.JournalEntry;

public class CreateJournalEntryCommandHandler
{
    private readonly IAccountingDbContext _dbContext;

    public CreateJournalEntryCommandHandler(IAccountingDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Guid> HandleAsync(CreateJournalEntryCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        if (await _dbContext.IsRequestProcessedAsync(command.RequestId, cancellationToken))
            return Guid.Empty; // Idempotent check

        _dbContext.AddProcessedCommand(new ProcessedCommand(command.RequestId, nameof(CreateJournalEntryCommand), DateTimeOffset.UtcNow));

        var journalEntry = SchoolERP.Domain.Accounting.JournalEntry.Create(
            command.OrganizationId,
            command.FinancialYearId,
            command.AccountingPeriodId,
            command.JournalDate,
            command.SourceModule,
            command.SourceReference,
            command.Description,
            command.VoucherId
        );

        var ledgerIds = command.Lines.ConvertAll(l => l.LedgerAccountId);
        var ledgers = await _dbContext.GetLedgerAccountsAsync(ledgerIds, cancellationToken);

        foreach (var lineDto in command.Lines)
        {
            var ledger = ledgers.Find(l => l.Id == lineDto.LedgerAccountId);
            if (ledger == null)
                throw new InvalidOperationException($"LedgerAccount {lineDto.LedgerAccountId} not found.");

            journalEntry.AddLine(ledger, lineDto.Amount, lineDto.LineNarration, lineDto.CostCenterId, lineDto.DimensionTags);
        }

        _dbContext.AddJournalEntry(journalEntry);
        
        _dbContext.AddAuditLog(new AccountingAuditLog(
            entityName: "JournalEntry",
            entityId: journalEntry.Id.ToString(),
            actionType: "CREATED",
            oldValue: null,
            newValue: "Draft",
            actor: "System", // Or command.UserId if passed
            timestamp: DateTimeOffset.UtcNow
        ));

        await _dbContext.SaveChangesAsync(cancellationToken);

        return journalEntry.Id;
    }
}
