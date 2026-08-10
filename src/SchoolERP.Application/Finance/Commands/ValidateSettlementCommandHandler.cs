using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SchoolERP.Domain.Finance;
using SchoolERP.Application.Interfaces;

namespace SchoolERP.Application.Finance.Commands;

public class ValidateSettlementCommandHandler : IRequestHandler<ValidateSettlementCommand>
{
    private readonly IFeeManagementDbContext _feeDbContext;

    public ValidateSettlementCommandHandler(
        IFeeManagementDbContext feeDbContext)
    {
        _feeDbContext = feeDbContext;
    }

    public async Task Handle(ValidateSettlementCommand request, CancellationToken cancellationToken)
    {
        var settlement = await _feeDbContext.GetFinancialSettlementAsync(request.SettlementId, cancellationToken);
        if (settlement == null)
            throw new Exception("Settlement not found");

        settlement.ValidateSettlement();

        await _feeDbContext.SaveChangesAsync(cancellationToken);
    }
}
