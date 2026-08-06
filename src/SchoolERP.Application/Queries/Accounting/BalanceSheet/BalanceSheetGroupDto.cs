namespace SchoolERP.Application.Queries.Accounting.BalanceSheet;

public class BalanceSheetGroupDto
{
    public Guid GroupId { get; init; }
    public string GroupCode { get; init; } = string.Empty;
    public string GroupName { get; init; } = string.Empty;

    public IReadOnlyCollection<BalanceSheetAccountDto> Accounts { get; init; } = Array.Empty<BalanceSheetAccountDto>();
    public IReadOnlyCollection<BalanceSheetGroupDto> SubGroups { get; init; } = Array.Empty<BalanceSheetGroupDto>();

    public decimal GroupTotal { get; init; }
}
