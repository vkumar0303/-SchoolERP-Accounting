using System;
using MediatR;
using SchoolERP.Domain.Finance;

namespace SchoolERP.Application.Finance.Commands;

public class CompleteSettlementCommand : IRequest<AccountingPostingRequest>
{
    public Guid SettlementId { get; set; }
}
