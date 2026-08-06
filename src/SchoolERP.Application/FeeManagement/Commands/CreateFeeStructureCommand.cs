using System;

namespace SchoolERP.Application.FeeManagement.Commands;

public class CreateFeeStructureCommand
{
    public Guid OrganizationId { get; set; }
    public Guid AcademicSessionId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
