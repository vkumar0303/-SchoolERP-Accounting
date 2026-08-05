using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.Queries.Accounting.Ledger;

public class GetLedgerStatementQueryHandler
{
    private readonly ILedgerStatementReader _reader;

    public GetLedgerStatementQueryHandler(ILedgerStatementReader reader)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
    }

    public async Task<LedgerStatementDto> HandleAsync(GetLedgerStatementQuery query, CancellationToken cancellationToken = default)
    {
        // 1. Pure Input Validation
        if (query.OrganizationId == Guid.Empty)
            throw new ArgumentException("OrganizationId cannot be empty.", nameof(query));
        if (query.FinancialYearId == Guid.Empty)
            throw new ArgumentException("FinancialYearId cannot be empty.", nameof(query));
        if (query.LedgerAccountId == Guid.Empty)
            throw new ArgumentException("LedgerAccountId cannot be empty.", nameof(query));
        if (query.FromDate > query.ToDate)
            throw new ArgumentException("FromDate cannot be greater than ToDate.", nameof(query));
        if (query.BranchId.HasValue && query.BranchId.Value == Guid.Empty)
            throw new ArgumentException("BranchId cannot be empty.", nameof(query));

        // 2. Fetch raw data from Reader
        var data = await _reader.ReadStatementAsync(query, cancellationToken);

        // 3. Business Logic: Running Balance and Format Conversion
        var openingSigned = data.OpeningSignedBalance;
        var runningSigned = openingSigned;

        var transactionDtos = new List<LedgerTransactionDto>(data.Transactions.Count);

        foreach (var txn in data.Transactions)
        {
            runningSigned += (txn.DebitAmount - txn.CreditAmount);

            transactionDtos.Add(new LedgerTransactionDto
            {
                AccountingDate = txn.AccountingDate,
                VoucherNumber = txn.VoucherNumber,
                VoucherType = txn.VoucherType,
                Particulars = txn.Particulars,
                JournalEntryId = txn.JournalEntryId,
                JournalEntryLineId = txn.JournalEntryLineId,
                DebitAmount = txn.DebitAmount,
                CreditAmount = txn.CreditAmount,
                IsReversal = txn.IsReversal,
                ReversalOfJournalEntryId = txn.ReversalOfJournalEntryId,
                Balance = ConvertToBalanceDto(runningSigned)
            });
        }

        var closingSigned = runningSigned;

        // 4. Reconciliation Invariant Check
        var expectedClosingSigned = openingSigned + data.TotalDebits - data.TotalCredits;
        if (closingSigned != expectedClosingSigned)
        {
            throw new InvalidOperationException($"Reconciliation invariant failed! Calculated Closing: {closingSigned}, Expected: {expectedClosingSigned}");
        }

        // 5. Construct final DTO
        return new LedgerStatementDto
        {
            LedgerAccountId = data.LedgerAccountId,
            AccountCode = data.AccountCode,
            AccountName = data.AccountName,
            AccountType = data.AccountType,
            NormalBalance = data.NormalBalance,
            FinancialYearId = query.FinancialYearId,
            FromDate = query.FromDate,
            ToDate = query.ToDate,
            BranchId = query.BranchId,
            OpeningBalance = ConvertToBalanceDto(openingSigned),
            TotalDebits = data.TotalDebits,
            TotalCredits = data.TotalCredits,
            ClosingBalance = ConvertToBalanceDto(closingSigned),
            Transactions = transactionDtos
        };
    }

    public static AccountingBalanceDto ConvertToBalanceDto(decimal signedAmount)
    {
        if (signedAmount > 0)
        {
            return new AccountingBalanceDto(signedAmount, AccountingBalanceSide.Debit);
        }
        else if (signedAmount < 0)
        {
            return new AccountingBalanceDto(Math.Abs(signedAmount), AccountingBalanceSide.Credit);
        }
        else
        {
            return new AccountingBalanceDto(0m, AccountingBalanceSide.Zero);
        }
    }
}
