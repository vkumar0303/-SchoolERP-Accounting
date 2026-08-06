using System;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.Commands;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Application.FeeManagement.Handlers;

public class ChangeAcademicSessionStatusHandler
{
    private readonly IFeeManagementDbContext _dbContext;

    public ChangeAcademicSessionStatusHandler(IFeeManagementDbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    public async Task HandleAsync(ChangeAcademicSessionStatusCommand command, CancellationToken cancellationToken = default)
    {
        if (command == null) throw new ArgumentNullException(nameof(command));

        var session = await _dbContext.GetAcademicSessionAsync(command.SessionId, cancellationToken);
        if (session == null)
            throw new InvalidOperationException($"AcademicSession with ID {command.SessionId} not found.");

        if (command.NewStatus == AcademicSessionStatus.Active)
        {
            session.Activate();
        }
        else if (command.NewStatus == AcademicSessionStatus.Closed)
        {
            session.Close();
        }

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
