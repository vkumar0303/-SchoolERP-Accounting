using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.FeeManagement.Handlers;

public class AddFeeHeadToStructureHandler
{
    private readonly IFeeManagementDbContext _dbContext;

    public AddFeeHeadToStructureHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task HandleAsync(AddFeeHeadToStructureCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var structure = await _dbContext.GetFeeStructureAsync(command.FeeStructureId, cancellationToken);
        if (structure == null)
            throw new InvalidOperationException($"FeeStructure with ID {command.FeeStructureId} not found.");

        structure.AddFeeHead(command.FeeHeadId, new Money(command.Amount));

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
