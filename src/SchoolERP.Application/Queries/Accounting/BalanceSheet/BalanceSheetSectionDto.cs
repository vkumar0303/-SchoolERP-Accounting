namespace SchoolERP.Application.Queries.Accounting.BalanceSheet;

public class BalanceSheetSectionDto
{
    public IReadOnlyCollection<BalanceSheetGroupDto> RootGroups { get; init; } = Array.Empty<BalanceSheetGroupDto>();
    public decimal SectionTotal { get; init; }
}
