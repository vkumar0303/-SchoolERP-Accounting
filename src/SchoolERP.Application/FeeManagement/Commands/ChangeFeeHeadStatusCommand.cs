using System;

namespace SchoolERP.Application.FeeManagement.Commands;

public class ChangeFeeHeadStatusCommand
{
    public Guid FeeHeadId { get; set; }
    public bool IsActive { get; set; }
}
