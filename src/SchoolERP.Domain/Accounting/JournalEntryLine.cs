using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class JournalEntryLine : Entity
{
    public Guid JournalEntryId { get; private set; }
    public Guid LedgerAccountId { get; private set; }
    public string LineNarration { get; private set; }
    public decimal DebitAmount { get; private set; }
    public decimal CreditAmount { get; private set; }
    public Guid? CostCenterId { get; private set; }
    public string? DimensionTags { get; private set; }

    // Protected constructor for persistence frameworks
    protected JournalEntryLine() { LineNarration = null!; }

    internal JournalEntryLine(Guid journalEntryId, Guid ledgerAccountId, string lineNarration, decimal debitAmount, decimal creditAmount, Guid? costCenterId = null, string? dimensionTags = null)
    {
        if (debitAmount < 0)
            throw new DomainException("Debit amount cannot be negative.");
        if (creditAmount < 0)
            throw new DomainException("Credit amount cannot be negative.");
        
        if (debitAmount == 0 && creditAmount == 0)
            throw new DomainException("A journal line must have either a positive debit or a positive credit.");
        if (debitAmount > 0 && creditAmount > 0)
            throw new DomainException("A journal line cannot have both debit and credit amounts.");
            
        if (string.IsNullOrWhiteSpace(lineNarration))
            throw new DomainException("Line narration cannot be empty.");

        Id = Guid.NewGuid();
        JournalEntryId = journalEntryId;
        LedgerAccountId = ledgerAccountId;
        LineNarration = lineNarration.Trim();
        DebitAmount = debitAmount;
        CreditAmount = creditAmount;
        CostCenterId = costCenterId;
        DimensionTags = dimensionTags;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
