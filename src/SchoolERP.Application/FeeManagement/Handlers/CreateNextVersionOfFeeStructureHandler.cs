using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;

namespace SchoolERP.Application.FeeManagement.Handlers;

public class CreateNextVersionOfFeeStructureHandler
{
    private readonly IFeeManagementDbContext _dbContext;

    public CreateNextVersionOfFeeStructureHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Guid> HandleAsync(CreateNextVersionOfFeeStructureCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var structure = await _dbContext.GetFeeStructureAsync(command.ExistingFeeStructureId, cancellationToken);
        if (structure == null)
            throw new InvalidOperationException($"FeeStructure with ID {command.ExistingFeeStructureId} not found.");

        var nextVersion = structure.CreateNextVersion();
        
        _dbContext.AddFeeStructure(nextVersion);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return nextVersion.Id;
    }
}
