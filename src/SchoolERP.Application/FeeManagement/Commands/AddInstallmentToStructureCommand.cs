using System;

namespace SchoolERP.Application.FeeManagement.Commands;

public class AddInstallmentToStructureCommand
{
    public Guid FeeStructureId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateOnly DueDate { get; set; }
    public int GracePeriodDays { get; set; }
    public int Sequence { get; set; }
    public decimal LateFeeAmount { get; set; }
}
