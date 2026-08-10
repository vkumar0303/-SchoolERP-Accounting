using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.Accounting;

public class JournalEntryLine : Entity
{
    public Guid JournalEntryId { get; private set; }
    public Guid LedgerAccountId { get; private set; }
    public string LineNarration { get; private set; }
    public decimal Amount { get; private set; }
    public Guid? CostCenterId { get; private set; }
    public string? DimensionTags { get; private set; }

    // Protected constructor for persistence frameworks
    protected JournalEntryLine() { LineNarration = null!; }

    internal JournalEntryLine(Guid journalEntryId, Guid ledgerAccountId, string lineNarration, decimal amount, Guid? costCenterId = null, string? dimensionTags = null)
    {
        if (amount == 0)
            throw new DomainException("Amount cannot be zero.");
            
        if (string.IsNullOrWhiteSpace(lineNarration))
            throw new DomainException("Line narration cannot be empty.");

        Id = Guid.NewGuid();
        JournalEntryId = journalEntryId;
        LedgerAccountId = ledgerAccountId;
        LineNarration = lineNarration.Trim();
        Amount = amount;
        CostCenterId = costCenterId;
        DimensionTags = dimensionTags;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
