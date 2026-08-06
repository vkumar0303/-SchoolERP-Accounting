using System;
using System.Collections.Generic;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Application.FeeManagement.DTOs;

public class FeeStructureDto
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid AcademicSessionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public FeeStructureStatus Status { get; set; }
    public int Version { get; set; }
    public Guid? Supersedes { get; set; }
    public Guid? SupersededBy { get; set; }

    public List<FeeStructureItemDto> Items { get; set; } = new();
    public List<InstallmentDto> Installments { get; set; } = new();
}

public class FeeStructureItemDto
{
    public Guid Id { get; set; }
    public Guid FeeHeadId { get; set; }
    public decimal Amount { get; set; }
}

public class InstallmentDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public int GracePeriodDays { get; set; }
    public int Sequence { get; set; }
    public decimal Amount { get; set; }
}
