using System;
using MediatR;

namespace SchoolERP.Application.Finance.Commands;

public class CompleteSettlementCommand : IRequest
{
    public Guid SettlementId { get; set; }
}
