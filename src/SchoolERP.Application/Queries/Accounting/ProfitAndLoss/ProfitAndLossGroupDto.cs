using System;
using System.Collections.Generic;

namespace SchoolERP.Application.Queries.Accounting.ProfitAndLoss;

public record ProfitAndLossGroupDto
{
    public Guid GroupId { get; init; }
    public string GroupCode { get; init; } = string.Empty;
    public string GroupName { get; init; } = string.Empty;
    
    public IReadOnlyList<ProfitAndLossGroupDto> SubGroups { get; init; } = Array.Empty<ProfitAndLossGroupDto>();
    public IReadOnlyList<ProfitAndLossAccountDto> Accounts { get; init; } = Array.Empty<ProfitAndLossAccountDto>();
    
    public decimal GroupTotal { get; init; }
}
