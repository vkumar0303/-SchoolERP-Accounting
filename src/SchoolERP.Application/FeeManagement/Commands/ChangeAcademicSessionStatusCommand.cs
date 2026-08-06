using System;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Application.FeeManagement.Commands;

public class ChangeAcademicSessionStatusCommand
{
    public Guid SessionId { get; set; }
    public AcademicSessionStatus NewStatus { get; set; }
}
