using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SchoolERP.Infrastructure.Persistence;

public class SchoolErpDbContextFactory : IDesignTimeDbContextFactory<SchoolErpDbContext>
{
    public SchoolErpDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<SchoolErpDbContext>();
        optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=SchoolERP_Accounting_Design;Trusted_Connection=True;MultipleActiveResultSets=true");

        return new SchoolErpDbContext(optionsBuilder.Options);
    }
}
