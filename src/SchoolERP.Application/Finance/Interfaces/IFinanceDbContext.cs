using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SchoolERP.Domain.Finance;
using SchoolERP.Domain.Shared;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Finance.Interfaces;

public interface IFinanceDbContext
{
    DbSet<FinancialSettlement> FinanceSettlements { get; }
    DbSet<SettlementAllocation> FinanceAllocations { get; }
    DbSet<ProcessedCommand> FinanceProcessedCommands { get; }
    
    DatabaseFacade Database { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
