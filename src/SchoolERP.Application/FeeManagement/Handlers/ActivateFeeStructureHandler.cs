using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;

namespace SchoolERP.Application.FeeManagement.Handlers;

public class ActivateFeeStructureHandler
{
    private readonly IFeeManagementDbContext _dbContext;

    public ActivateFeeStructureHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task HandleAsync(ActivateFeeStructureCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var structure = await _dbContext.GetFeeStructureAsync(command.FeeStructureId, cancellationToken);
        if (structure == null)
            throw new InvalidOperationException($"FeeStructure with ID {command.FeeStructureId} not found.");

        structure.Activate();

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
