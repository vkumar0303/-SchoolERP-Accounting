using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;
using SchoolERP.Domain.FeeManagement.Events;

namespace SchoolERP.Domain.FeeManagement;

public class StudentFeeAssignment : Entity
{
    public Guid OrganizationId { get; private set; }
    public Guid AcademicSessionId { get; private set; }
    public Guid StudentId { get; private set; }
    public Guid FeeStructureId { get; private set; }

    private readonly List<FeeDemand> _demands = new();
    public IReadOnlyCollection<FeeDemand> Demands => _demands.AsReadOnly();

    public decimal AdvanceBalance { get; private set; }

    public AssignmentStatus Status { get; private set; }
    public byte[] RowVersion { get; private set; } = Array.Empty<byte>();

    public DateTimeOffset? LastGeneratedOn { get; private set; }
    public Guid? GeneratedByUserId { get; private set; }
    public int GenerationVersion { get; private set; }

    protected StudentFeeAssignment() { }

    public StudentFeeAssignment(Guid organizationId, Guid academicSessionId, Guid studentId, Guid feeStructureId)
    {
        if (organizationId == Guid.Empty) throw new DomainException("OrganizationId cannot be empty.");
        if (academicSessionId == Guid.Empty) throw new DomainException("AcademicSessionId cannot be empty.");
        if (studentId == Guid.Empty) throw new DomainException("StudentId cannot be empty.");
        if (feeStructureId == Guid.Empty) throw new DomainException("FeeStructureId cannot be empty.");

        OrganizationId = organizationId;
        AcademicSessionId = academicSessionId;
        StudentId = studentId;
        FeeStructureId = feeStructureId;
        AdvanceBalance = 0;
        Status = AssignmentStatus.Draft;
        GenerationVersion = 0;
    }

    // GenerateDemand removed in favor of GenerateFeeDemands

    public void RecordAdvance(decimal amount)
    {
        if (amount <= 0) throw new DomainException("Advance amount must be greater than zero.");
        AdvanceBalance += amount;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void ConsumeAdvance(decimal amount)
    {
        if (amount <= 0) throw new DomainException("Amount to consume must be greater than zero.");
        if (amount > AdvanceBalance) throw new DomainException("Cannot consume more advance than is available.");
        
        AdvanceBalance -= amount;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    // Helper to get a demand
    public FeeDemand GetDemand(Guid demandId)
    {
        var demand = _demands.SingleOrDefault(d => d.Id == demandId);
        if (demand == null) throw new DomainException("Demand not found in this assignment.");
        return demand;
    }

    internal void GenerateDemandForTest(Guid installmentId, DateOnly demandDate, DateOnly dueDate, Money baseAmount, int feeStructureVersion = 1)
    {
        var demand = new FeeDemand(Id, installmentId, demandDate, dueDate, baseAmount, AcademicSessionId, feeStructureVersion);
        demand.Generate($"TEST-{installmentId.ToString().Substring(0, 4)}", Guid.NewGuid());
        _demands.Add(demand);
    }

    public void GenerateFeeDemands(FeeStructure feeStructure, IFeeDemandNumberGenerator generator, string organizationCode, string sessionName, long nextSequenceStart, Guid generatedByUserId)
    {
        if (feeStructure.Id != FeeStructureId)
            throw new DomainException("FeeStructure mismatch.");

        if (Status == AssignmentStatus.Completed || Status == AssignmentStatus.Superseded || Status == AssignmentStatus.Cancelled)
            throw new DomainException($"Cannot generate demands for assignment in status {Status}.");

        // Idempotency check: if all installments are already generated, just return
        if (feeStructure.Installments.All(inst => _demands.Any(d => d.InstallmentId == inst.Id && d.Status != FeeDemandStatus.Cancelled)))
        {
            return;
        }

        long currentSeq = nextSequenceStart;

        foreach (var installment in feeStructure.Installments.OrderBy(i => i.DueDate))
        {
            // Skip already generated installments
            if (_demands.Any(d => d.InstallmentId == installment.Id && d.Status != FeeDemandStatus.Cancelled))
                continue;

            // Get the installment's amount directly
            var baseAmount = installment.Amount;

            var demand = new FeeDemand(Id, installment.Id, DateOnly.FromDateTime(DateTimeOffset.UtcNow.Date), installment.DueDate, baseAmount, AcademicSessionId, feeStructure.Version);
            
            string demandNumber = generator.Generate(organizationCode, sessionName, currentSeq);
            demand.Generate(demandNumber, generatedByUserId);
            
            _demands.Add(demand);
            currentSeq++;
        }

        if (_demands.Any())
        {
            Status = AssignmentStatus.Active;
            LastGeneratedOn = DateTimeOffset.UtcNow;
            GeneratedByUserId = generatedByUserId;
            GenerationVersion++;
            UpdatedAt = DateTimeOffset.UtcNow;

            AddDomainEvent(new FeeDemandGeneratedEvent(Id, GeneratedByUserId.Value, DateTimeOffset.UtcNow));
        }
    }

    public void LockStructure()
    {
        if (Status == AssignmentStatus.Draft)
            throw new DomainException("Cannot lock structure of a draft assignment. Demands must be generated first.");
        
        if (Status == AssignmentStatus.Active)
        {
            Status = AssignmentStatus.Frozen;
            UpdatedAt = DateTimeOffset.UtcNow;
        }
    }
}
