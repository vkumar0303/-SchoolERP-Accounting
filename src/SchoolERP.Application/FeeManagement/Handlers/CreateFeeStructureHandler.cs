using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Application.FeeManagement.Handlers;

public class CreateFeeStructureHandler
{
    private readonly IFeeManagementDbContext _dbContext;

    public CreateFeeStructureHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Guid> HandleAsync(CreateFeeStructureCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var structure = new FeeStructure(
            command.OrganizationId,
            command.AcademicSessionId,
            command.Name,
            command.Description
        );

        _dbContext.AddFeeStructure(structure);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return structure.Id;
    }
}
