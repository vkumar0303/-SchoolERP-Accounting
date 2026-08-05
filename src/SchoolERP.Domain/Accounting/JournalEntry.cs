using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class JournalEntry : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid VoucherId { get; private set; }
    public Guid FinancialYearId { get; private set; }
    public Guid AccountingPeriodId { get; private set; }
    
    public DateOnly JournalDate { get; private set; }
    public JournalEntryStatus Status { get; private set; }
    public string Description { get; private set; }
    
    public DateTimeOffset? FinalizedAt { get; private set; }
    public DateTimeOffset? PostedAt { get; private set; }
    public string? PostedBy { get; private set; }
    public DateTimeOffset? ReversedAt { get; private set; }
    public string? ReversedBy { get; private set; }
    public Guid? ReversalOfJournalEntryId { get; private set; }
    public Guid? ReversedByJournalEntryId { get; private set; }

    private readonly List<JournalEntryLine> _lines = new();
    public IReadOnlyCollection<JournalEntryLine> Lines => _lines.AsReadOnly();

    public decimal TotalDebit => _lines.Sum(l => l.DebitAmount);
    public decimal TotalCredit => _lines.Sum(l => l.CreditAmount);
    public bool IsBalanced => TotalDebit == TotalCredit;

    protected JournalEntry() { Description = null!; }

    private JournalEntry(Voucher voucher, string description)
    {
        if (voucher.Status != VoucherStatus.Approved)
            throw new DomainException($"Cannot create journal entry from voucher in status '{voucher.Status}'. Voucher must be Approved.");

        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Journal entry description cannot be empty.");

        Id = Guid.NewGuid();
        OrganizationId = voucher.OrganizationId;
        VoucherId = voucher.Id;
        FinancialYearId = voucher.FinancialYearId;
        AccountingPeriodId = voucher.AccountingPeriodId;
        JournalDate = voucher.VoucherDate;
        Description = description.Trim();
        Status = JournalEntryStatus.Draft;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public static JournalEntry CreateFromVoucher(Voucher voucher, string description)
    {
        return new JournalEntry(voucher, description);
    }

    public static JournalEntry CreateReversal(Voucher reversalVoucher, JournalEntry originalJournal, string description)
    {
        var reversal = new JournalEntry(reversalVoucher, description);
        reversal.ReversalOfJournalEntryId = originalJournal.Id;
        return reversal;
    }

    public void AddDebitLine(LedgerAccount ledgerAccount, decimal amount, string description)
    {
        ValidateLineAddition(ledgerAccount);
        
        var line = new JournalEntryLine(Id, ledgerAccount.Id, description, amount, 0m);
        _lines.Add(line);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void AddCreditLine(LedgerAccount ledgerAccount, decimal amount, string description)
    {
        ValidateLineAddition(ledgerAccount);
        
        var line = new JournalEntryLine(Id, ledgerAccount.Id, description, 0m, amount);
        _lines.Add(line);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void AddReversalLine(LedgerAccount ledgerAccount, decimal debitAmount, decimal creditAmount, string description)
    {
        if (Status != JournalEntryStatus.Draft)
            throw new DomainException($"Cannot add lines to a journal entry in status '{Status}'.");

        if (ledgerAccount.OrganizationId != OrganizationId)
            throw new DomainException("LedgerAccount must belong to the same Organization as the JournalEntry.");

        // Deliberately skipping IsActive and AllowDirectPosting checks for reversal

        var line = new JournalEntryLine(Id, ledgerAccount.Id, description, debitAmount, creditAmount);
        _lines.Add(line);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void RemoveLine(Guid lineId)
    {
        if (Status != JournalEntryStatus.Draft)
            throw new DomainException("Cannot remove lines from a non-draft journal entry.");

        var line = _lines.FirstOrDefault(l => l.Id == lineId);
        if (line != null)
        {
            _lines.Remove(line);
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }

    private void ValidateLineAddition(LedgerAccount ledgerAccount)
    {
        if (Status != JournalEntryStatus.Draft)
            throw new DomainException($"Cannot add lines to a journal entry in status '{Status}'.");

        if (ledgerAccount.OrganizationId != OrganizationId)
            throw new DomainException("LedgerAccount must belong to the same Organization as the JournalEntry.");

        if (!ledgerAccount.IsActive)
            throw new DomainException("Cannot post to an inactive LedgerAccount.");

        if (!ledgerAccount.AllowDirectPosting)
            throw new DomainException("Cannot post directly to a control account (AllowDirectPosting is false).");
    }

    public void Finalize(FinancialYear financialYear, AccountingPeriod accountingPeriod)
    {
        if (Status != JournalEntryStatus.Draft)
            throw new DomainException($"Cannot finalize journal entry in status '{Status}'.");

        if (financialYear.Id != FinancialYearId)
            throw new DomainException("Supplied FinancialYear does not match JournalEntry's FinancialYearId.");

        if (accountingPeriod.Id != AccountingPeriodId)
            throw new DomainException("Supplied AccountingPeriod does not match JournalEntry's AccountingPeriodId.");

        if (financialYear.Status != FinancialYearStatus.Open)
            throw new DomainException("Cannot finalize journal entry because the FinancialYear is no longer Open.");

        if (accountingPeriod.Status != AccountingPeriodStatus.Open)
            throw new DomainException("Cannot finalize journal entry because the AccountingPeriod is no longer Open.");

        if (_lines.Count < 2)
            throw new DomainException("Journal entry must have at least 2 lines to be finalized.");

        if (TotalDebit <= 0 || TotalCredit <= 0)
            throw new DomainException("Journal entry must have positive total debit and credit amounts.");

        if (!IsBalanced)
            throw new DomainException("Journal entry must be balanced (TotalDebit == TotalCredit) to be finalized.");

        Status = JournalEntryStatus.Finalized;
        FinalizedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void MarkPosted(string userId, DateTimeOffset postedAt)
    {
        if (Status != JournalEntryStatus.Finalized)
            throw new DomainException($"Cannot post a journal entry in status '{Status}'. Journal entry must be Finalized.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("User ID cannot be blank.");

        Status = JournalEntryStatus.Posted;
        PostedBy = userId.Trim();
        PostedAt = postedAt;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void MarkReversed(Guid reversedByJournalEntryId, string reversedBy, DateTimeOffset reversedAt)
    {
        if (Status != JournalEntryStatus.Posted)
            throw new DomainException($"Cannot reverse a journal entry in status '{Status}'. Journal entry must be Posted.");

        if (string.IsNullOrWhiteSpace(reversedBy))
            throw new DomainException("ReversedBy user ID cannot be blank.");

        Status = JournalEntryStatus.Reversed;
        ReversedByJournalEntryId = reversedByJournalEntryId;
        ReversedBy = reversedBy.Trim();
        ReversedAt = reversedAt;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
