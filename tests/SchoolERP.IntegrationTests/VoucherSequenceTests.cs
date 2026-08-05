using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SchoolERP.Application.Accounting.Commands;
using SchoolERP.Application.Accounting.Handlers;
using SchoolERP.Domain.Accounting;
using SchoolERP.Infrastructure.Persistence;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace SchoolERP.IntegrationTests;

public class VoucherSequenceTests : IAsyncLifetime
{
    private readonly string _databaseName;
    private readonly string _connectionString;
    private ServiceProvider _serviceProvider = null!;
    private SchoolErpDbContext _dbContext = null!;

    public VoucherSequenceTests()
    {
        _databaseName = $"SchoolERP_Accounting_SeqTest_{Guid.NewGuid()}";
        _connectionString = $"Server=(localdb)\\MSSQLLocalDB;Database={_databaseName};Trusted_Connection=True;MultipleActiveResultSets=true";
    }

    public async Task InitializeAsync()
    {
        var services = new ServiceCollection();
        
        services.AddDbContext<SchoolErpDbContext>(options =>
            options.UseSqlServer(_connectionString));
            
        _serviceProvider = services.BuildServiceProvider();

        _dbContext = _serviceProvider.GetRequiredService<SchoolErpDbContext>();
        await _dbContext.Database.MigrateAsync();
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
    public async Task Allocate_First_Number_Returns_1()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);
        var handler = new AllocateVoucherNumberHandler(_dbContext, allocator);

        var result = await handler.HandleAsync(new AllocateVoucherNumberCommand
        {
            OrganizationId = org.Id,
            FinancialYearId = fy.Id,
            VoucherType = VoucherType.Receipt
        });

        Assert.Equal("REC/2026-27/000001", result);
    }

    [Fact]
    public async Task Allocate_Sequential_Numbers()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);
        var handler = new AllocateVoucherNumberHandler(_dbContext, allocator);

        Assert.Equal("REC/2026-27/000001", await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Receipt }));
        Assert.Equal("REC/2026-27/000002", await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Receipt }));
        Assert.Equal("REC/2026-27/000003", await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Receipt }));
    }

    [Fact]
    public async Task Independent_Voucher_Types()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);
        var handler = new AllocateVoucherNumberHandler(_dbContext, allocator);

        Assert.Equal("REC/2026-27/000001", await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Receipt }));
        Assert.Equal("PAY/2026-27/000001", await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Payment }));
        Assert.Equal("JV/2026-27/000001", await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Journal }));
    }

    [Fact]
    public async Task Independent_Financial_Years()
    {
        var org = new Organization("Test Org");
        var fy1 = org.AddFinancialYear("2025-26", new DateOnly(2025, 4, 1), new DateOnly(2026, 3, 31));
        var fy2 = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);
        var handler = new AllocateVoucherNumberHandler(_dbContext, allocator);

        Assert.Equal("REC/2025-26/000001", await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy1.Id, VoucherType = VoucherType.Receipt }));
        Assert.Equal("REC/2026-27/000001", await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy2.Id, VoucherType = VoucherType.Receipt }));
    }

    [Fact]
    public async Task Independent_Organizations()
    {
        var org1 = new Organization("Test Org 1");
        var fy1 = org1.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        
        var org2 = new Organization("Test Org 2");
        var fy2 = org2.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        
        _dbContext.Organizations.Add(org1);
        _dbContext.Organizations.Add(org2);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);

        var handler1 = new AllocateVoucherNumberHandler(_dbContext, allocator);
        Assert.Equal("REC/2026-27/000001", await handler1.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org1.Id, FinancialYearId = fy1.Id, VoucherType = VoucherType.Receipt }));

        var handler2 = new AllocateVoucherNumberHandler(_dbContext, allocator);
        Assert.Equal("REC/2026-27/000001", await handler2.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org2.Id, FinancialYearId = fy2.Id, VoucherType = VoucherType.Receipt }));
    }

    [Fact]
    public async Task Rejects_Closed_Financial_Year()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        var period = fy.AddPeriod("Period", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        period.Lock();
        period.Close();
        fy.BeginClosing();
        fy.Close();
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);
        var handler = new AllocateVoucherNumberHandler(_dbContext, allocator);

        await Assert.ThrowsAnyAsync<Exception>(() => handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Receipt }));
    }

    [Fact]
    public async Task Rejects_Wrong_Organization()
    {
        var org1 = new Organization("Test Org 1");
        var fy1 = org1.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        
        var org2 = new Organization("Test Org 2");
        _dbContext.Organizations.Add(org1);
        _dbContext.Organizations.Add(org2);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);
        var handler = new AllocateVoucherNumberHandler(_dbContext, allocator);

        await Assert.ThrowsAnyAsync<Exception>(() => handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org2.Id, FinancialYearId = fy1.Id, VoucherType = VoucherType.Receipt }));
    }

    [Fact]
    public async Task Maximum_Number_Rejects()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        
        var seq = new VoucherNumberSequence(org.Id, fy.Id, VoucherType.Receipt);
        // Force LastNumber to 999999 using reflection or by creating 999999 sequences (too slow).
        var prop = typeof(VoucherNumberSequence).GetProperty("LastNumber");
        prop!.SetValue(seq, 999999);
        
        _dbContext.Organizations.Add(org);
        _dbContext.VoucherNumberSequences.Add(seq);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);
        var handler = new AllocateVoucherNumberHandler(_dbContext, allocator);

        await Assert.ThrowsAnyAsync<Exception>(() => handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Receipt }));
    }

    [Fact]
    public async Task Concurrent_Existing_Sequence()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        
        var seq = new VoucherNumberSequence(org.Id, fy.Id, VoucherType.Receipt);
        var prop = typeof(VoucherNumberSequence).GetProperty("LastNumber");
        prop!.SetValue(seq, 100);
        
        _dbContext.Organizations.Add(org);
        _dbContext.VoucherNumberSequences.Add(seq);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);

        var tasks = Enumerable.Range(0, 10).Select(_ => 
            allocator.AllocateNextNumberAsync(org.Id, fy.Id, VoucherType.Receipt)
        ).ToArray();

        var results = await Task.WhenAll(tasks);

        Assert.Equal(10, results.Length);
        Assert.Equal(10, results.Distinct().Count());
        var sortedResults = results.OrderBy(x => x).ToList();
        Assert.Equal(Enumerable.Range(101, 10).ToList(), sortedResults);

        var finalSeq = await _dbContext.VoucherNumberSequences.AsNoTracking().FirstAsync();
        Assert.Equal(110, finalSeq.LastNumber);
    }

    [Fact]
    public async Task Concurrent_First_Allocation()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);

        var tasks = Enumerable.Range(0, 10).Select(_ => 
            allocator.AllocateNextNumberAsync(org.Id, fy.Id, VoucherType.Receipt)
        ).ToArray();

        var results = await Task.WhenAll(tasks);

        Assert.Equal(10, results.Length);
        Assert.Equal(10, results.Distinct().Count());
        var sortedResults = results.OrderBy(x => x).ToList();
        Assert.Equal(Enumerable.Range(1, 10).ToList(), sortedResults);

        var seqs = await _dbContext.VoucherNumberSequences.AsNoTracking().ToListAsync();
        Assert.Single(seqs);
        Assert.Equal(10, seqs[0].LastNumber);
    }

    [Fact]
    public async Task Concurrent_High_Contention()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        var seq = new VoucherNumberSequence(org.Id, fy.Id, VoucherType.Receipt);
        
        // Seed up to 200 using reflection to bypass internal constructor rules if needed
        var lastNumberProp = typeof(VoucherNumberSequence).GetProperty("LastNumber");
        lastNumberProp.SetValue(seq, 200);

        _dbContext.Organizations.Add(org);
        _dbContext.VoucherNumberSequences.Add(seq);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);

        var tasks = Enumerable.Range(0, 25).Select(_ => 
            allocator.AllocateNextNumberAsync(org.Id, fy.Id, VoucherType.Receipt)
        ).ToArray();

        var results = await Task.WhenAll(tasks);

        Assert.Equal(25, results.Length);
        Assert.Equal(25, results.Distinct().Count());
        var sortedResults = results.OrderBy(x => x).ToList();
        Assert.Equal(Enumerable.Range(201, 25).ToList(), sortedResults);

        var finalSeq = await _dbContext.VoucherNumberSequences.AsNoTracking().FirstAsync();
        Assert.Equal(225, finalSeq.LastNumber);
    }

    [Fact]
    public async Task Cancellation_Gap_Not_Reused()
    {
        var org = new Organization("Test Org");
        var fy = org.AddFinancialYear("2026-27", new DateOnly(2026, 4, 1), new DateOnly(2027, 3, 31));
        
        _dbContext.Organizations.Add(org);
        await _dbContext.SaveChangesAsync();

        var allocator = new VoucherNumberAllocator(_serviceProvider);
        var handler = new AllocateVoucherNumberHandler(_dbContext, allocator);

        var first = await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Receipt });
        Assert.Equal("REC/2026-27/000001", first);

        // We simulate a gap by just not doing anything with `first` and allocating again
        var second = await handler.HandleAsync(new AllocateVoucherNumberCommand { OrganizationId = org.Id, FinancialYearId = fy.Id, VoucherType = VoucherType.Receipt });
        Assert.Equal("REC/2026-27/000002", second);
    }
}
