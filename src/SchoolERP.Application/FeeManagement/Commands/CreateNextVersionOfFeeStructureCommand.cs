using System;

namespace SchoolERP.Application.FeeManagement.Commands;

public class CreateNextVersionOfFeeStructureCommand
{
    public Guid ExistingFeeStructureId { get; set; }
}
