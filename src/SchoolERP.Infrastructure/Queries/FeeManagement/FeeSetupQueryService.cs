using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SchoolERP.Application.FeeManagement.DTOs;
using SchoolERP.Application.FeeManagement.Queries;

namespace SchoolERP.Infrastructure.Queries.FeeManagement;

public class SqlDateOnlyTypeHandler : SqlMapper.TypeHandler<DateOnly>
{
    public override void SetValue(IDbDataParameter parameter, DateOnly date)
    {
        parameter.Value = date.ToDateTime(TimeOnly.MinValue);
    }

    public override DateOnly Parse(object value)
    {
        return DateOnly.FromDateTime((DateTime)value);
    }
}

public class FeeSetupQueryService : IFeeSetupQueryService
{
    static FeeSetupQueryService()
    {
        SqlMapper.AddTypeHandler(new SqlDateOnlyTypeHandler());
    }

    private readonly string _connectionString;

    public FeeSetupQueryService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection") ?? "";
    }

    private IDbConnection CreateConnection() => new SqlConnection(_connectionString);

    public async Task<List<FeeHeadDto>> GetFeeHeadsAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        using var connection = CreateConnection();
        const string sql = @"
            SELECT Id, OrganizationId, Code, Name, Description, IsRecurring, IsActive, AccountMappingCode 
            FROM fee.FeeHeads 
            WHERE OrganizationId = @OrganizationId";

        var result = await connection.QueryAsync<FeeHeadDto>(sql, new { OrganizationId = organizationId });
        return result.AsList();
    }

    public async Task<FeeHeadDto?> GetFeeHeadByIdAsync(Guid feeHeadId, CancellationToken cancellationToken = default)
    {
        using var connection = CreateConnection();
        const string sql = @"
            SELECT Id, OrganizationId, Code, Name, Description, IsRecurring, IsActive, AccountMappingCode 
            FROM fee.FeeHeads 
            WHERE Id = @FeeHeadId";

        return await connection.QuerySingleOrDefaultAsync<FeeHeadDto>(sql, new { FeeHeadId = feeHeadId });
    }

    public async Task<List<AcademicSessionDto>> GetAcademicSessionsAsync(Guid organizationId, CancellationToken cancellationToken = default)
    {
        using var connection = CreateConnection();
        const string sql = @"
            SELECT Id, OrganizationId, Name, StartDate, EndDate, Status 
            FROM fee.AcademicSessions 
            WHERE OrganizationId = @OrganizationId";

        var result = await connection.QueryAsync<AcademicSessionDto>(sql, new { OrganizationId = organizationId });
        return result.AsList();
    }

    public async Task<AcademicSessionDto?> GetAcademicSessionByIdAsync(Guid sessionId, CancellationToken cancellationToken = default)
    {
        using var connection = CreateConnection();
        const string sql = @"
            SELECT Id, OrganizationId, Name, StartDate, EndDate, Status 
            FROM fee.AcademicSessions 
            WHERE Id = @SessionId";

        return await connection.QuerySingleOrDefaultAsync<AcademicSessionDto>(sql, new { SessionId = sessionId });
    }

    public async Task<List<FeeStructureDto>> GetFeeStructuresAsync(Guid organizationId, Guid sessionId, CancellationToken cancellationToken = default)
    {
        using var connection = CreateConnection();
        const string sql = @"
            SELECT Id, OrganizationId, AcademicSessionId, Name, Description, Status, Version, Supersedes, SupersededBy 
            FROM fee.FeeStructures 
            WHERE OrganizationId = @OrganizationId AND AcademicSessionId = @SessionId";

        var result = await connection.QueryAsync<FeeStructureDto>(sql, new { OrganizationId = organizationId, SessionId = sessionId });
        return result.AsList();
    }

    public async Task<FeeStructureDto?> GetFeeStructureByIdAsync(Guid structureId, CancellationToken cancellationToken = default)
    {
        using var connection = CreateConnection();
        const string sql = @"
            SELECT Id, OrganizationId, AcademicSessionId, Name, Description, Status, Version, Supersedes, SupersededBy 
            FROM fee.FeeStructures 
            WHERE Id = @StructureId;

            SELECT Id, FeeHeadId, AmountValue as Amount 
            FROM fee.FeeStructureItems 
            WHERE FeeStructureId = @StructureId;

            SELECT Id, Name, DueDate, GracePeriodDays, Sequence, AmountValue as Amount 
            FROM fee.Installments 
            WHERE FeeStructureId = @StructureId;";

        using var multi = await connection.QueryMultipleAsync(sql, new { StructureId = structureId });
        var structure = await multi.ReadSingleOrDefaultAsync<FeeStructureDto>();
        
        if (structure != null)
        {
            var items = await multi.ReadAsync<FeeStructureItemDto>();
            var installments = await multi.ReadAsync<InstallmentDto>();
            
            structure.Items = items.ToList();
            structure.Installments = installments.OrderBy(i => i.DueDate).ToList();
        }

        return structure;
    }
}
