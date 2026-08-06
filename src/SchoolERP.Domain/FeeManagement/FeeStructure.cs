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
    
    public int Version { get; private set; }
    public FeeStructureStatus Status { get; private set; }
    public Guid? Supersedes { get; private set; }
    public Guid? SupersededBy { get; private set; }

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
        Version = 1;
        Status = FeeStructureStatus.Draft;
    }

    private FeeStructure(Guid organizationId, Guid academicSessionId, string name, string description, int version, Guid supersedes)
    {
        OrganizationId = organizationId;
        AcademicSessionId = academicSessionId;
        Name = name;
        Description = description;
        Version = version;
        Supersedes = supersedes;
        Status = FeeStructureStatus.Draft;
    }

    public void AddFeeHead(Guid feeHeadId, Money amount)
    {
        if (Status != FeeStructureStatus.Draft) throw new DomainException("Cannot modify FeeStructure after it has been activated.");
        if (_items.Any(i => i.FeeHeadId == feeHeadId)) throw new DomainException("FeeHead is already added to this structure.");

        _items.Add(new FeeStructureItem(Id, feeHeadId, amount));
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void AddInstallment(string name, DateOnly dueDate, int gracePeriodDays, int sequence, Money amount)
    {
        if (Status != FeeStructureStatus.Draft) throw new DomainException("Cannot modify FeeStructure after it has been activated.");
        if (_installments.Any(i => i.Sequence == sequence)) throw new DomainException("An installment with this sequence already exists.");
        if (_installments.Any(i => i.DueDate >= dueDate)) throw new DomainException("Installment due dates must be strictly increasing.");

        _installments.Add(new Installment(Id, name, dueDate, gracePeriodDays, sequence, amount));
        // Keep sorted by sequence just in case
        _installments.Sort((a, b) => a.Sequence.CompareTo(b.Sequence));
        
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void Activate()
    {
        if (Status != FeeStructureStatus.Draft) throw new DomainException("Only draft FeeStructures can be activated.");
        if (!_items.Any()) throw new DomainException("FeeStructure must contain at least one FeeHead before activation.");
        if (!_installments.Any()) throw new DomainException("FeeStructure must contain at least one Installment before activation.");

        Status = FeeStructureStatus.Active;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void MarkSuperseded(Guid newVersionId)
    {
        if (Status != FeeStructureStatus.Active) throw new DomainException("Only active FeeStructures can be superseded.");
        if (newVersionId == Guid.Empty) throw new DomainException("New version ID must be provided.");

        Status = FeeStructureStatus.Superseded;
        SupersededBy = newVersionId;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public FeeStructure CreateNextVersion()
    {
        if (Status != FeeStructureStatus.Active) throw new DomainException("Can only create next version from an active structure.");

        var next = new FeeStructure(OrganizationId, AcademicSessionId, Name, Description, Version + 1, Id);
        foreach (var item in _items)
        {
            next._items.Add(new FeeStructureItem(next.Id, item.FeeHeadId, item.Amount));
        }
        foreach (var inst in _installments)
        {
            next._installments.Add(new Installment(next.Id, inst.Name, inst.DueDate, inst.GracePeriodDays, inst.Sequence, inst.Amount));
        }

        return next;
    }
}
