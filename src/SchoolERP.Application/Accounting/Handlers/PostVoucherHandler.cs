using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Accounting.Commands;
using SchoolERP.Application.Exceptions;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Accounting.Handlers;

public class PostVoucherHandler
{
    private readonly IAccountingDbContext _dbContext;
    private readonly IAccountingTransactionManager _transactionManager;
    private readonly AccountingPostingService _postingService;

    public PostVoucherHandler(
        IAccountingDbContext dbContext,
        IAccountingTransactionManager transactionManager,
        AccountingPostingService postingService)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _transactionManager = transactionManager ?? throw new ArgumentNullException(nameof(transactionManager));
        _postingService = postingService ?? throw new ArgumentNullException(nameof(postingService));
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

            // Delegate to Domain Service
            _postingService.Post(voucher, journalEntry, financialYear, accountingPeriod, ledgers, command.UserId);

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
