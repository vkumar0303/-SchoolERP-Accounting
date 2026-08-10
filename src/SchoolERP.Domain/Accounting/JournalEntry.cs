using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class JournalEntry : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid? VoucherId { get; private set; } // Optional now
    public Guid FinancialYearId { get; private set; }
    public Guid AccountingPeriodId { get; private set; }
    
    public string SourceModule { get; private set; }
    public string SourceReference { get; private set; }
    public string EntryNumber { get; private set; }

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

    protected JournalEntry() { Description = null!; SourceModule = null!; SourceReference = null!; EntryNumber = null!; }

    private JournalEntry(
        Guid organizationId,
        Guid financialYearId,
        Guid accountingPeriodId,
        DateOnly journalDate,
        string sourceModule,
        string sourceReference,
        string description,
        Guid? voucherId = null)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new DomainException("Journal entry description cannot be empty.");
        if (string.IsNullOrWhiteSpace(sourceModule))
            throw new DomainException("Journal entry SourceModule cannot be empty.");
        if (string.IsNullOrWhiteSpace(sourceReference))
            throw new DomainException("Journal entry SourceReference cannot be empty.");

        Id = Guid.NewGuid();
        OrganizationId = organizationId;
        FinancialYearId = financialYearId;
        AccountingPeriodId = accountingPeriodId;
        JournalDate = journalDate;
        Description = description.Trim();
        SourceModule = sourceModule.Trim();
        SourceReference = sourceReference.Trim();
        VoucherId = voucherId;
        Status = JournalEntryStatus.Draft;
        EntryNumber = $"JE-{DateTimeOffset.UtcNow:yyyyMMddHHmmssFFF}"; // Generate simple number, should ideally use sequence
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public static JournalEntry Create(
        Guid organizationId,
        Guid financialYearId,
        Guid accountingPeriodId,
        DateOnly journalDate,
        string sourceModule,
        string sourceReference,
        string description,
        Guid? voucherId = null)
    {
        return new JournalEntry(organizationId, financialYearId, accountingPeriodId, journalDate, sourceModule, sourceReference, description, voucherId);
    }

    public static JournalEntry CreateFromVoucher(Voucher voucher, string description)
    {
        if (voucher.Status != VoucherStatus.Approved)
            throw new DomainException($"Cannot create journal entry from voucher in status '{voucher.Status}'. Voucher must be Approved.");

        return new JournalEntry(
            organizationId: voucher.OrganizationId,
            financialYearId: voucher.FinancialYearId,
            accountingPeriodId: voucher.AccountingPeriodId,
            journalDate: voucher.VoucherDate,
            sourceModule: "Voucher",
            sourceReference: voucher.VoucherNumber,
            description: description,
            voucherId: voucher.Id);
    }

    public JournalEntry CreateReversal(string reversedByUserId, string description)
    {
        if (Status != JournalEntryStatus.Posted)
            throw new DomainException($"Cannot create reversal from journal entry in status '{Status}'. It must be Posted.");

        var reversal = new JournalEntry(
            organizationId: OrganizationId,
            financialYearId: FinancialYearId,
            accountingPeriodId: AccountingPeriodId,
            journalDate: DateOnly.FromDateTime(DateTime.UtcNow),
            sourceModule: SourceModule,
            sourceReference: $"REV-{SourceReference}",
            description: description,
            voucherId: VoucherId);
            
        reversal.ReversalOfJournalEntryId = Id;
        
        // Invert all lines
        foreach(var line in _lines)
        {
            reversal.AddReversalLine(line.LedgerAccountId, line.CreditAmount, line.DebitAmount, $"Reversal of: {line.LineNarration}");
        }

        return reversal;
    }

    public void AddDebitLine(LedgerAccount ledgerAccount, decimal amount, string lineNarration, Guid? costCenterId = null, string? dimensionTags = null)
    {
        ValidateLineAddition(ledgerAccount);
        
        var line = new JournalEntryLine(Id, ledgerAccount.Id, lineNarration, amount, 0m, costCenterId, dimensionTags);
        _lines.Add(line);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void AddCreditLine(LedgerAccount ledgerAccount, decimal amount, string lineNarration, Guid? costCenterId = null, string? dimensionTags = null)
    {
        ValidateLineAddition(ledgerAccount);
        
        var line = new JournalEntryLine(Id, ledgerAccount.Id, lineNarration, 0m, amount, costCenterId, dimensionTags);
        _lines.Add(line);
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    internal void AddReversalLine(Guid ledgerAccountId, decimal debitAmount, decimal creditAmount, string lineNarration)
    {
        if (Status != JournalEntryStatus.Draft)
            throw new DomainException($"Cannot add lines to a journal entry in status '{Status}'.");

        var line = new JournalEntryLine(Id, ledgerAccountId, lineNarration, debitAmount, creditAmount);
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

    public IReadOnlyCollection<LedgerPosting> Post(string userId, DateTimeOffset postedAt)
    {
        if (Status == JournalEntryStatus.Posted)
            throw new DomainException("Already posted");

        if (Status != JournalEntryStatus.Finalized)
            throw new DomainException($"Cannot post a journal entry in status '{Status}'. Journal entry must be Finalized.");

        if (!_lines.Any())
            throw new DomainException("Journal must have at least one line");

        if (TotalDebit != TotalCredit)
            throw new DomainException("Journal entry must be balanced (TotalDebit == TotalCredit) to be posted.");

        if (string.IsNullOrWhiteSpace(userId))
            throw new DomainException("User ID cannot be blank.");

        Status = JournalEntryStatus.Posted;
        PostedBy = userId.Trim();
        PostedAt = postedAt;
        UpdatedAt = DateTimeOffset.UtcNow;

        var postings = new List<LedgerPosting>();
        foreach(var line in _lines)
        {
            if (line.DebitAmount > 0)
                postings.Add(new LedgerPosting(Id, line.LedgerAccountId, line.DebitAmount, postedAt));
            if (line.CreditAmount > 0)
                postings.Add(new LedgerPosting(Id, line.LedgerAccountId, -line.CreditAmount, postedAt));
        }

        return postings.AsReadOnly();
    }

    public void MarkReversed(Guid reversedByJournalEntryId, string reversedBy, DateTimeOffset reversedAt)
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
