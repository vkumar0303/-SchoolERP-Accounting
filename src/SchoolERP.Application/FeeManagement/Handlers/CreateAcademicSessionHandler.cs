using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Application.FeeManagement.Handlers;

public class CreateAcademicSessionHandler
{
    private readonly IFeeManagementDbContext _dbContext;

    public CreateAcademicSessionHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task<Guid> HandleAsync(CreateAcademicSessionCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var session = new AcademicSession(
            command.OrganizationId,
            command.Name,
            command.StartDate,
            command.EndDate
        );

        _dbContext.AddAcademicSession(session);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return session.Id;
    }
}
