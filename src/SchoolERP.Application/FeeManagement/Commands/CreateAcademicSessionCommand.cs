using System;

namespace SchoolERP.Application.FeeManagement.Commands;

public class CreateAcademicSessionCommand
{
    public Guid OrganizationId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
