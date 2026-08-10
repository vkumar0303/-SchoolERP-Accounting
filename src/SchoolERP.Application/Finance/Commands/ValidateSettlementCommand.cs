using System;
using MediatR;

namespace SchoolERP.Application.Finance.Commands;

public class ValidateSettlementCommand : IRequest
{
    public Guid SettlementId { get; set; }
}
