using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.Queries.Accounting.Ledger;

namespace SchoolERP.Application.Queries.Accounting.TrialBalance;

public class GetTrialBalanceQueryHandler
{
    private readonly ITrialBalanceReader _reader;

    public GetTrialBalanceQueryHandler(ITrialBalanceReader reader)
    {
        _reader = reader ?? throw new ArgumentNullException(nameof(reader));
    }

    public async Task<TrialBalanceDto> Handle(GetTrialBalanceQuery request, CancellationToken cancellationToken)
    {
        if (request.OrganizationId == Guid.Empty)
            throw new ArgumentException("OrganizationId cannot be empty.", nameof(request.OrganizationId));
        if (request.FinancialYearId == Guid.Empty)
            throw new ArgumentException("FinancialYearId cannot be empty.", nameof(request.FinancialYearId));
        if (request.FromDate > request.ToDate)
            throw new ArgumentException("FromDate cannot be later than ToDate.", nameof(request.FromDate));

        var rawData = await _reader.ReadTrialBalanceAsync(request, cancellationToken);

        var rows = rawData
            .Where(data => 
                request.IncludeZeroBalanceAccounts || 
                data.OpeningSigned != 0 || 
                data.PeriodDebits != 0 || 
                data.PeriodCredits != 0 || 
                (data.OpeningSigned + data.PeriodDebits - data.PeriodCredits) != 0)
            .Select(data =>
            {
                var openingBalance = GetLedgerStatementQueryHandler.ConvertToBalanceDto(data.OpeningSigned);
                var closingSigned = data.OpeningSigned + data.PeriodDebits - data.PeriodCredits;
                var closingBalance = GetLedgerStatementQueryHandler.ConvertToBalanceDto(closingSigned);

                return new TrialBalanceRowDto
                {
                    LedgerAccountId = data.LedgerAccountId,
                    AccountCode = data.AccountCode,
                    AccountName = data.AccountName,
                    AccountType = data.AccountType,
                    NormalBalance = data.NormalBalance,
                    AccountGroupId = data.AccountGroupId,
                    AccountGroupCode = data.AccountGroupCode,
                    AccountGroupName = data.AccountGroupName,
                    OpeningBalance = openingBalance,
                    TotalDebits = data.PeriodDebits,
                    TotalCredits = data.PeriodCredits,
                    ClosingBalance = closingBalance
                };
            })
            .ToList();

        decimal totalOpeningDebits = rows.Where(x => x.OpeningBalance.Side == AccountingBalanceSide.Debit).Sum(x => x.OpeningBalance.Amount);
        decimal totalOpeningCredits = rows.Where(x => x.OpeningBalance.Side == AccountingBalanceSide.Credit).Sum(x => x.OpeningBalance.Amount);
        
        decimal totalPeriodDebits = rows.Sum(x => x.TotalDebits);
        decimal totalPeriodCredits = rows.Sum(x => x.TotalCredits);

        decimal totalClosingDebits = rows.Where(x => x.ClosingBalance.Side == AccountingBalanceSide.Debit).Sum(x => x.ClosingBalance.Amount);
        decimal totalClosingCredits = rows.Where(x => x.ClosingBalance.Side == AccountingBalanceSide.Credit).Sum(x => x.ClosingBalance.Amount);

        bool isOpeningBalanced = totalOpeningDebits == totalOpeningCredits;
        bool isPeriodBalanced = totalPeriodDebits == totalPeriodCredits;
        bool isClosingBalanced = totalClosingDebits == totalClosingCredits;
        
        bool isBalanced = isOpeningBalanced && isPeriodBalanced && isClosingBalanced;

        return new TrialBalanceDto
        {
            OrganizationId = request.OrganizationId,
            FinancialYearId = request.FinancialYearId,
            FromDate = request.FromDate,
            ToDate = request.ToDate,
            BranchId = request.BranchId,
            Rows = rows,
            TotalOpeningDebits = totalOpeningDebits,
            TotalOpeningCredits = totalOpeningCredits,
            TotalPeriodDebits = totalPeriodDebits,
            TotalPeriodCredits = totalPeriodCredits,
            TotalClosingDebits = totalClosingDebits,
            TotalClosingCredits = totalClosingCredits,
            IsOpeningBalanced = isOpeningBalanced,
            IsPeriodBalanced = isPeriodBalanced,
            IsClosingBalanced = isClosingBalanced,
            IsBalanced = isBalanced
        };
    }
}
