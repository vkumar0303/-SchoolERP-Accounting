using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;

namespace SchoolERP.Application.FeeManagement.Handlers;

public class ChangeFeeHeadStatusHandler
{
    private readonly IFeeManagementDbContext _dbContext;

    public ChangeFeeHeadStatusHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task HandleAsync(ChangeFeeHeadStatusCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var feeHead = await _dbContext.GetFeeHeadAsync(command.FeeHeadId, cancellationToken);
        if (feeHead == null)
            throw new InvalidOperationException($"FeeHead with ID {command.FeeHeadId} not found.");

        if (command.IsActive)
        {
            feeHead.Activate();
        }
        else
        {
            feeHead.Deactivate();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
