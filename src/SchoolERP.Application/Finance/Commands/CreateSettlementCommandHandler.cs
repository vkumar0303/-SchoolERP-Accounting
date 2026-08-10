using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SchoolERP.Domain.Finance;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Finance.Commands;

public class CreateSettlementCommandHandler : IRequestHandler<CreateSettlementCommand, Guid>
{
    private readonly IFeeManagementDbContext _feeDbContext;
    private readonly IAccountingDbContext _accountingDbContext;

    public CreateSettlementCommandHandler(
        IFeeManagementDbContext feeDbContext,
        IAccountingDbContext accountingDbContext)
    {
        _feeDbContext = feeDbContext;
        _accountingDbContext = accountingDbContext;
    }

    public async Task<Guid> Handle(CreateSettlementCommand request, CancellationToken cancellationToken)
    {
        // Idempotency check
        if (await _accountingDbContext.IsRequestProcessedAsync(request.RequestId.ToString(), cancellationToken))
        {
            throw new Exception("Duplicate request");
        }

        PaymentMethod paymentMethod = request.PaymentMethodType.ToUpperInvariant() switch
        {
            "CASH" => new CashPayment(request.Amount),
            "UPI" => new UPIPayment(request.Amount, request.UPITransactionId!, request.UPINumber!),
            "CARD" => new CardPayment(request.Amount, request.CardNetwork!, request.Last4Digits!, request.CardTransactionId!),
            "BANKTRANSFER" => new BankTransferPayment(request.Amount, request.BankName!, request.BankTransactionOrChequeNumber!, request.InstrumentDate!.Value),
            "CHEQUE" => new ChequePayment(request.Amount, request.BankName!, request.BankTransactionOrChequeNumber!, request.InstrumentDate!.Value),
            _ => throw new ArgumentException($"Invalid payment method type: {request.PaymentMethodType}")
        };

        var settlement = FinancialSettlement.Create(request.StudentId, request.AcademicSessionId, paymentMethod);

        _feeDbContext.AddFinancialSettlement(settlement);
        _accountingDbContext.AddProcessedCommand(new ProcessedCommand(request.RequestId.ToString(), "CreateSettlementCommand", DateTimeOffset.UtcNow));
        
        await _feeDbContext.SaveChangesAsync(cancellationToken);
        await _accountingDbContext.SaveChangesAsync(cancellationToken);

        return settlement.Id;
    }
}
