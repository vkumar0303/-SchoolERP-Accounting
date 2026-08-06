using System;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Application.FeeManagement.DTOs;

public class AcademicSessionDto
{
    public Guid Id { get; set; }
    public Guid OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public AcademicSessionStatus Status { get; set; }
}
