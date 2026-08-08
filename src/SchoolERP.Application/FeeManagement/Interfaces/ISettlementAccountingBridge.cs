using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.DTOs;

namespace SchoolERP.Application.FeeManagement.Interfaces;

public interface ISettlementAccountingBridge
{
    Task PostSettlementAsync(SettlementPostingInstruction instruction, CancellationToken cancellationToken = default);
    Task PostReversalAsync(SettlementReversalInstruction instruction, CancellationToken cancellationToken = default);
}
