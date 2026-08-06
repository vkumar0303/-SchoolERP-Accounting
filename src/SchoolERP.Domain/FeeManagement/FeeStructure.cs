using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement;

public class FeeStructure : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid AcademicSessionId { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public bool IsActive { get; private set; }

    private readonly List<FeeStructureItem> _items = new();
    public IReadOnlyCollection<FeeStructureItem> Items => _items.AsReadOnly();

    private readonly List<Installment> _installments = new();
    public IReadOnlyCollection<Installment> Installments => _installments.AsReadOnly();

    protected FeeStructure() { }

    public FeeStructure(Guid organizationId, Guid academicSessionId, string name, string description)
    {
        if (organizationId == Guid.Empty) throw new DomainException("OrganizationId cannot be empty.");
        if (academicSessionId == Guid.Empty) throw new DomainException("AcademicSessionId cannot be empty.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("FeeStructure name cannot be blank.");

        OrganizationId = organizationId;
        AcademicSessionId = academicSessionId;
        Name = name.Trim();
        Description = description?.Trim() ?? string.Empty;
        IsActive = false; // Must be explicitly activated
    }

    public void AddFeeHead(Guid feeHeadId, decimal amount)
    {
        if (IsActive) throw new DomainException("Cannot modify FeeStructure after it has been activated.");
        if (_items.Any(i => i.FeeHeadId == feeHeadId)) throw new DomainException("FeeHead is already added to this structure.");

        _items.Add(new FeeStructureItem(Id, feeHeadId, amount));
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void AddInstallment(string name, DateOnly dueDate, int gracePeriodDays, int sequence)
    {
        if (IsActive) throw new DomainException("Cannot modify FeeStructure after it has been activated.");
        if (_installments.Any(i => i.Sequence == sequence)) throw new DomainException("An installment with this sequence already exists.");
        if (_installments.Any(i => i.DueDate >= dueDate)) throw new DomainException("Installment due dates must be strictly increasing.");

        _installments.Add(new Installment(Id, name, dueDate, gracePeriodDays, sequence));
        // Keep sorted by sequence just in case
        _installments.Sort((a, b) => a.Sequence.CompareTo(b.Sequence));
        
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Activate()
    {
        if (!_items.Any()) throw new DomainException("FeeStructure must contain at least one FeeHead before activation.");
        if (!_installments.Any()) throw new DomainException("FeeStructure must contain at least one Installment before activation.");

        IsActive = true;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
