using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.FeeManagement.Handlers;

public class AddInstallmentToStructureHandler
{
    private readonly IFeeManagementDbContext _dbContext;

    public AddInstallmentToStructureHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task HandleAsync(AddInstallmentToStructureCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var structure = await _dbContext.GetFeeStructureAsync(command.FeeStructureId, cancellationToken);
        if (structure == null)
            throw new InvalidOperationException($"FeeStructure with ID {command.FeeStructureId} not found.");

        structure.AddInstallment(
            command.Name,
            command.DueDate,
            command.GracePeriodDays,
            command.Sequence,
            new Money(command.LateFeeAmount)
        );

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
