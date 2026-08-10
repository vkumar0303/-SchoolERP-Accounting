using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Interfaces;

public interface IAccountingDbContext
{
    Task<Voucher?> GetVoucherAsync(Guid voucherId, CancellationToken cancellationToken = default);
    Task<JournalEntry?> GetJournalEntryWithLinesAsync(Guid voucherId, CancellationToken cancellationToken = default);
    Task<JournalEntry?> GetJournalEntryByIdAsync(Guid journalEntryId, CancellationToken cancellationToken = default);
    Task<FinancialYear?> GetFinancialYearAsync(Guid financialYearId, CancellationToken cancellationToken = default);
    Task<AccountingPeriod?> GetAccountingPeriodAsync(Guid accountingPeriodId, CancellationToken cancellationToken = default);
    Task<List<LedgerAccount>> GetLedgerAccountsAsync(IEnumerable<Guid> ledgerAccountIds, CancellationToken cancellationToken = default);

    void AddVoucher(Voucher voucher);
    void AddJournalEntry(JournalEntry journalEntry);
    void AddLedgerPostings(IEnumerable<LedgerPosting> postings);
    void AddAuditLog(AccountingAuditLog auditLog);
    void AddProcessedCommand(ProcessedCommand command);
    
    Task<bool> IsRequestProcessedAsync(string requestId, CancellationToken cancellationToken = default);
    Task<List<LedgerPosting>> GetLedgerPostingsAsync(Guid accountId, DateTimeOffset? startDate, DateTimeOffset? endDate, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
