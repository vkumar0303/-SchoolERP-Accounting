using System;

namespace SchoolERP.Application.FeeManagement.Commands;

public class CreateFeeHeadCommand
{
    public Guid OrganizationId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsRecurring { get; set; }
    public string AccountMappingCode { get; set; } = string.Empty;
}
