using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;
using SchoolERP.Infrastructure.Persistence;
using SchoolERP.Infrastructure.Queries.FeeManagement;
using SchoolERP.Application.FeeManagement.DTOs;

namespace SchoolERP.IntegrationTests.FeeManagement;

public class FeeSetupIntegrationTests : IAsyncLifetime
{
    private ServiceProvider _serviceProvider = default!;
    private SchoolErpDbContext _dbContext = default!;
    private FeeSetupQueryService _queryService = default!;
    private string _connectionString = default!;

    public async Task InitializeAsync()
    {
        var config = new ConfigurationBuilder()
            .AddInMemoryCollection(new System.Collections.Generic.Dictionary<string, string?>
            {
                { "ConnectionStrings:DefaultConnection", "Server=(localdb)\\mssqllocaldb;Database=SchoolERP_FeeIntegrationTest;Trusted_Connection=True;MultipleActiveResultSets=true" }
            })
            .Build();

        _connectionString = config.GetConnectionString("DefaultConnection");

        var services = new ServiceCollection();
        services.AddDbContext<SchoolErpDbContext>(options =>
            options.UseSqlServer(_connectionString));
        services.AddSingleton<IConfiguration>(config);
        services.AddTransient<FeeSetupQueryService>();

        _serviceProvider = services.BuildServiceProvider();
        _dbContext = _serviceProvider.GetRequiredService<SchoolErpDbContext>();
        _queryService = _serviceProvider.GetRequiredService<FeeSetupQueryService>();

        await _dbContext.Database.EnsureDeletedAsync();
        await _dbContext.Database.EnsureCreatedAsync();
    }

    public async Task DisposeAsync()
    {
        if (_dbContext != null)
        {
            await _dbContext.Database.EnsureDeletedAsync();
            await _dbContext.DisposeAsync();
        }
        if (_serviceProvider != null)
        {
            await _serviceProvider.DisposeAsync();
        }
    }

    [Fact]
    public async Task Should_Save_And_Query_FeeSetup()
    {
        var orgId = Guid.NewGuid();

        // 1. Setup Session
        var session = new AcademicSession(orgId, "2024-2025", new DateOnly(2024, 4, 1), new DateOnly(2025, 3, 31));
        _dbContext.AcademicSessions.Add(session);

        // 2. Setup FeeHead
        var feeHead = new FeeHead(orgId, "TUIT", "Tuition Fee", "Monthly Tuition", true, "1000");
        _dbContext.FeeHeads.Add(feeHead);

        // 3. Setup FeeStructure
        var structure = new FeeStructure(orgId, session.Id, "Standard Grade 1", "Default fees");
        structure.AddFeeHead(feeHead.Id, new Money(5000, "INR"));
        structure.AddInstallment("Term 1", new DateOnly(2024, 4, 10), 5, 1, new Money(2500, "INR"));
        structure.AddInstallment("Term 2", new DateOnly(2024, 10, 10), 5, 2, new Money(2500, "INR"));
        _dbContext.FeeStructures.Add(structure);

        await _dbContext.SaveChangesAsync();

        // 4. Query using Dapper
        var sessions = await _queryService.GetAcademicSessionsAsync(orgId);
        Assert.Single(sessions);
        Assert.Equal("2024-2025", sessions.First().Name);

        var heads = await _queryService.GetFeeHeadsAsync(orgId);
        Assert.Single(heads);
        Assert.Equal("Tuition Fee", heads.First().Name);

        var structures = await _queryService.GetFeeStructuresAsync(orgId, session.Id);
        Assert.Single(structures);
        var structureDto = structures.First();
        Assert.Equal("Standard Grade 1", structureDto.Name);

        var structureDetails = await _queryService.GetFeeStructureByIdAsync(structure.Id);
        Assert.NotNull(structureDetails);
        Assert.Single(structureDetails.Items);
        Assert.Equal(5000m, structureDetails.Items.First().Amount);
        
        Assert.Equal(2, structureDetails.Installments.Count);
        Assert.Equal("Term 1", structureDetails.Installments.First().Name);
        Assert.Equal(2500m, structureDetails.Installments.First().Amount);
    }
}
