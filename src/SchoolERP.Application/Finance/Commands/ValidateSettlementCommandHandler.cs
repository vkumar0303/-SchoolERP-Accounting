using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Finance.Interfaces;

namespace SchoolERP.Application.Finance.Commands;

public class ValidateSettlementCommandHandler : IRequestHandler<ValidateSettlementCommand>
{
    private readonly IFinanceDbContext _dbContext;

    public ValidateSettlementCommandHandler(IFinanceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Handle(ValidateSettlementCommand request, CancellationToken cancellationToken)
    {
        var settlement = await _dbContext.FinanceSettlements
            .SingleOrDefaultAsync(x => x.Id == request.SettlementId, cancellationToken);

        if (settlement == null)
            throw new Exception("Settlement not found");

        settlement.Validate();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
