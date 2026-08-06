using System;
using System.Collections.Generic;

namespace SchoolERP.Application.Queries.Accounting.ProfitAndLoss;

public record ProfitAndLossSectionDto
{
    public IReadOnlyList<ProfitAndLossGroupDto> RootGroups { get; init; } = Array.Empty<ProfitAndLossGroupDto>();
    public IReadOnlyList<ProfitAndLossAccountDto> UngroupedAccounts { get; init; } = Array.Empty<ProfitAndLossAccountDto>();
    public decimal SectionTotal { get; init; }
}
