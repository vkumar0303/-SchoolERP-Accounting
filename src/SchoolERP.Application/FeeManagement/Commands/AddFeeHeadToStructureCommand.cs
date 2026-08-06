using System;

namespace SchoolERP.Application.FeeManagement.Commands;

public class AddFeeHeadToStructureCommand
{
    public Guid FeeStructureId { get; set; }
    public Guid FeeHeadId { get; set; }
    public decimal Amount { get; set; }
}
