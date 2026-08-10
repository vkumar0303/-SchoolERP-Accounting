using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Finance.Contracts;

namespace SchoolERP.Application.Finance.Interfaces;

public interface ISettlementAccountingBridge
{
    Task PostSettlementAsync(AccountingPostingRequest request, CancellationToken cancellationToken);
}
