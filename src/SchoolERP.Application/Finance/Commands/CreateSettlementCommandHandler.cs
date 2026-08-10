using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Finance.Interfaces;
using SchoolERP.Domain.Finance;
using SchoolERP.Domain.Shared;
using SchoolERP.Domain.Accounting;

namespace SchoolERP.Application.Finance.Commands;

public class CreateSettlementCommandHandler : IRequestHandler<CreateSettlementCommand, Guid>
{
    private readonly IFinanceDbContext _dbContext;

    public CreateSettlementCommandHandler(IFinanceDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Guid> Handle(CreateSettlementCommand request, CancellationToken cancellationToken)
    {
        // 1. Idempotency Check
        bool isProcessed = await _dbContext.FinanceProcessedCommands
            .AnyAsync(x => x.RequestId == request.RequestId.ToString() && x.CommandName == "CreateSettlementCommand", cancellationToken);
            
        if (isProcessed)
        {
            var existing = await _dbContext.FinanceSettlements.SingleOrDefaultAsync(x => x.SettlementRequestId == request.RequestId, cancellationToken);
            if (existing != null)
                return existing.Id;
            throw new InvalidOperationException("Request was processed but settlement not found");
        }

        // 2. Map Payment Method
        PaymentMethod paymentMethod = request.PaymentMethodType switch
        {
            "Cash" => new CashPayment(request.PaymentAmount, request.PaymentDate),
            "UPI" => new UPIPayment(request.PaymentAmount, request.PaymentDate, request.TransactionId!, request.Provider!),
            "BankTransfer" => new BankTransferPayment(request.PaymentAmount, request.PaymentDate, request.ReferenceNumber!, request.BankName!),
            "Cheque" => new ChequePayment(request.PaymentAmount, request.PaymentDate, request.ChequeNumber!, request.BankName!, request.BranchName!),
            "Card" => new CardPayment(request.PaymentAmount, request.PaymentDate, request.AuthorizationCode!, request.LastFourDigits!, request.Network!),
            _ => throw new ArgumentException($"Invalid payment method type: {request.PaymentMethodType}")
        };

        // 3. Create Aggregate
        var settlement = FinancialSettlement.Create(
            request.OrganizationId,
            request.StudentId,
            request.AcademicSessionId,
            request.RequestId,
            paymentMethod);

        // 4. Persistence with transaction boundary
        using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        
        _dbContext.FinanceSettlements.Add(settlement);
        _dbContext.FinanceProcessedCommands.Add(new ProcessedCommand(request.RequestId.ToString(), "CreateSettlementCommand", DateTimeOffset.UtcNow)
        {
            Module = "Finance" // Adding Module indicator as discussed
        });

        await _dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return settlement.Id;
    }
}
