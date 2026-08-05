using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Accounting.Commands;
using SchoolERP.Application.Exceptions;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Accounting.Handlers;

public class ReverseVoucherHandler
{
    private readonly IAccountingDbContext _dbContext;
    private readonly IAccountingTransactionManager _transactionManager;
    private readonly AccountingReversalService _reversalService;

    public ReverseVoucherHandler(
        IAccountingDbContext dbContext,
        IAccountingTransactionManager transactionManager,
        AccountingReversalService reversalService)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _transactionManager = transactionManager ?? throw new ArgumentNullException(nameof(transactionManager));
        _reversalService = reversalService ?? throw new ArgumentNullException(nameof(reversalService));
    }

    public async Task HandleAsync(ReverseVoucherCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));
        if (command.OriginalVoucherId == Guid.Empty) throw new ArgumentException("OriginalVoucherId is required.", nameof(command));
        if (command.TargetFinancialYearId == Guid.Empty) throw new ArgumentException("TargetFinancialYearId is required.", nameof(command));
        if (command.TargetAccountingPeriodId == Guid.Empty) throw new ArgumentException("TargetAccountingPeriodId is required.", nameof(command));
        if (string.IsNullOrWhiteSpace(command.ReversalVoucherNumber)) throw new ArgumentException("ReversalVoucherNumber is required.", nameof(command));
        if (string.IsNullOrWhiteSpace(command.UserId)) throw new ArgumentException("UserId is required.", nameof(command));
        if (string.IsNullOrWhiteSpace(command.Reason)) throw new ArgumentException("Reason is required.", nameof(command));

        await using var transaction = await _transactionManager.BeginTransactionAsync(cancellationToken);

        try
        {
            var originalVoucher = await _dbContext.GetVoucherAsync(command.OriginalVoucherId, cancellationToken);
            if (originalVoucher == null)
                throw new InvalidOperationException($"Original Voucher {command.OriginalVoucherId} not found.");

            var originalJournal = await _dbContext.GetJournalEntryWithLinesAsync(command.OriginalVoucherId, cancellationToken);
            if (originalJournal == null)
                throw new InvalidOperationException($"Original JournalEntry for Voucher {command.OriginalVoucherId} not found.");

            var targetFinancialYear = await _dbContext.GetFinancialYearAsync(command.TargetFinancialYearId, cancellationToken);
            if (targetFinancialYear == null)
                throw new InvalidOperationException($"Target FinancialYear {command.TargetFinancialYearId} not found.");

            var targetAccountingPeriod = await _dbContext.GetAccountingPeriodAsync(command.TargetAccountingPeriodId, cancellationToken);
            if (targetAccountingPeriod == null)
                throw new InvalidOperationException($"Target AccountingPeriod {command.TargetAccountingPeriodId} not found.");

            var ledgerIds = originalJournal.Lines.Select(l => l.LedgerAccountId).Distinct().ToList();
            var ledgers = await _dbContext.GetLedgerAccountsAsync(ledgerIds, cancellationToken);

            if (ledgers.Count != ledgerIds.Count)
                throw new InvalidOperationException("One or more referenced LedgerAccounts were not found.");

            var (reversalVoucher, reversalJournal) = _reversalService.Reverse(
                originalVoucher,
                originalJournal,
                targetFinancialYear,
                targetAccountingPeriod,
                ledgers,
                command.ReversalVoucherNumber,
                command.ReversalDate,
                command.Reason,
                command.UserId);

            _dbContext.AddVoucher(reversalVoucher);
            _dbContext.AddJournalEntry(reversalJournal);

            await _dbContext.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);
        }
        catch (AccountingConcurrencyException)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw; // Propagate concurrency issues
        }
        catch (Exception)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
