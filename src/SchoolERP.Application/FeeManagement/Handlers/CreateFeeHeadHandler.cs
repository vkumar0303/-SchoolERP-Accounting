using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Application.FeeManagement.Handlers;

public class CreateFeeHeadHandler
{
    private readonly IFeeManagementDbContext _dbContext;

    public CreateFeeHeadHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Guid> HandleAsync(CreateFeeHeadCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var feeHead = new FeeHead(
            command.OrganizationId,
            command.Code,
            command.Name,
            command.Description,
            command.IsRecurring,
            command.AccountMappingCode
        );

        _dbContext.AddFeeHead(feeHead);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return feeHead.Id;
    }
}
