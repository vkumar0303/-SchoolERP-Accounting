using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Accounting.Commands;
using SchoolERP.Application.Exceptions;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.Accounting.Handlers;

public class PostVoucherHandler
{
    private readonly IAccountingDbContext _dbContext;
    private readonly IAccountingTransactionManager _transactionManager;
    public PostVoucherHandler(
        IAccountingDbContext dbContext,
        IAccountingTransactionManager transactionManager)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _transactionManager = transactionManager ?? throw new ArgumentNullException(nameof(transactionManager));
    }

    public async Task HandleAsync(PostVoucherCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));
        if (command.VoucherId == Guid.Empty) throw new ArgumentException("VoucherId is required.", nameof(command));
        if (string.IsNullOrWhiteSpace(command.UserId)) throw new ArgumentException("UserId is required.", nameof(command));

        await using var transaction = await _transactionManager.BeginTransactionAsync(cancellationToken);

        try
        {
            var voucher = await _dbContext.GetVoucherAsync(command.VoucherId, cancellationToken);
            if (voucher == null)
                throw new InvalidOperationException($"Voucher {command.VoucherId} not found.");

            var journalEntry = await _dbContext.GetJournalEntryWithLinesAsync(command.VoucherId, cancellationToken);
            if (journalEntry == null)
                throw new InvalidOperationException($"JournalEntry for Voucher {command.VoucherId} not found.");

            var financialYear = await _dbContext.GetFinancialYearAsync(voucher.FinancialYearId, cancellationToken);
            if (financialYear == null)
                throw new InvalidOperationException($"FinancialYear {voucher.FinancialYearId} not found.");

            var periodId = journalEntry.AccountingPeriodId;
            if (periodId == Guid.Empty) throw new InvalidOperationException("JournalEntry has no AccountingPeriodId.");
            var accountingPeriod = await _dbContext.GetAccountingPeriodAsync(periodId, cancellationToken);
            if (accountingPeriod == null)
                throw new InvalidOperationException($"AccountingPeriod {periodId} not found.");

            var ledgerIds = journalEntry.Lines.Select(l => l.LedgerAccountId).Distinct().ToList();
            var ledgers = await _dbContext.GetLedgerAccountsAsync(ledgerIds, cancellationToken);

            if (ledgers.Count != ledgerIds.Count)
                throw new InvalidOperationException("One or more referenced LedgerAccounts were not found.");

            // Perform Voucher validations that were previously in AccountingPostingService
            if (voucher.Status != VoucherStatus.Approved)
                throw new DomainException($"Cannot post a voucher in '{voucher.Status}' status. Must be Approved.");

            // Identity Matches
            if (journalEntry.VoucherId != voucher.Id)
                throw new DomainException("JournalEntry does not belong to the supplied Voucher.");

            // Validate FinancialYear & AccountingPeriod
            if (financialYear.Status != FinancialYearStatus.Open)
                throw new DomainException($"Cannot post. FinancialYear is in '{financialYear.Status}' status. Must be Open.");

            if (accountingPeriod.Status != AccountingPeriodStatus.Open)
                throw new DomainException($"Cannot post. AccountingPeriod is in '{accountingPeriod.Status}' status. Must be Open.");

            // Post Voucher
            var postedAt = DateTimeOffset.UtcNow;
            voucher.MarkPosted(command.UserId, postedAt);

            // Delegate to Domain Aggregate
            var ledgerPostings = journalEntry.Post(command.UserId, postedAt);
            
            _dbContext.AddLedgerPostings(ledgerPostings);
            
            _dbContext.AddAuditLog(new AccountingAuditLog(
                entityName: "Voucher",
                entityId: voucher.Id.ToString(),
                actionType: "Post",
                oldValue: "Approved",
                newValue: "Posted",
                actor: command.UserId,
                timestamp: postedAt
            ));

            await _dbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch (AccountingConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw; // Let application surface this specific exception
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
