using System;
using System.Collections.Generic;
using System.Linq;
using SchoolERP.Domain.Shared;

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
    }

    public void GenerateDemand(Guid installmentId, DateOnly demandDate, DateOnly dueDate, decimal baseAmount)
    {
        if (_demands.Any(d => d.InstallmentId == installmentId && d.Status != FeeDemandStatus.Cancelled))
        {
            throw new DomainException("An active demand for this installment already exists.");
        }

        var demand = new FeeDemand(Id, installmentId, demandDate, dueDate, baseAmount);
        demand.FinalizeDemand();
        _demands.Add(demand);
        
        UpdatedAt = DateTimeOffset.UtcNow;
    }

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
        var demand = _demands.FirstOrDefault(d => d.Id == demandId);
        if (demand == null) throw new DomainException($"Demand {demandId} not found in this assignment.");
        return demand;
    }
}
