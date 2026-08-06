namespace SchoolERP.Application.Queries.Accounting.BalanceSheet;

public class BalanceSheetDto
{
    public BalanceSheetSectionDto Assets { get; init; } = null!;
    public BalanceSheetSectionDto Liabilities { get; init; } = null!;
    public BalanceSheetSectionDto Equity { get; init; } = null!;

    public decimal TotalAssets { get; init; }
    public decimal TotalLiabilitiesAndEquity { get; init; }

    public bool IsBalanced { get; init; }
    public bool AccountingEquationSatisfied { get; init; }
    public decimal Difference { get; init; }
}
