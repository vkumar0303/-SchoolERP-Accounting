using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using SchoolERP.Application.FeeManagement.DTOs;
using SchoolERP.Application.FeeManagement.Interfaces;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.FeeManagement.Commands;

public class CreateSettlementCommandHandler
{
    private readonly IFeeManagementDbContext _context;

    public CreateSettlementCommandHandler(IFeeManagementDbContext context)
    {
        _context = context;
    }

    public async Task<Guid> Handle(CreateSettlementCommand request, CancellationToken cancellationToken)
    {
        // 1. Check for Idempotency
        var existingSettlement = await _context.GetFinancialSettlementByRequestIdAsync(request.SettlementRequestId, cancellationToken);
        if (existingSettlement != null)
        {
            // If the payload is different (e.g. amount or type), reject it as a conflict
            if (existingSettlement.Type.ToString() != request.SettlementType || 
                existingSettlement.PaymentMethod.Amount != request.PaymentAmount)
            {
                throw new InvalidOperationException("A settlement request with the same ID but a different payload was detected (Replay attack).");
            }
            return existingSettlement.Id; // Already processed
        }

        // 2. Parse Type
        if (!Enum.TryParse<SettlementType>(request.SettlementType, out var settlementType))
            throw new ArgumentException("Invalid SettlementType");

        // 3. Create Payment Method
        PaymentMethod paymentMethod = request.PaymentMethodType switch
        {
            "Cash" => new CashPayment(request.PaymentAmount, request.PaymentDate),
            "Cheque" => new ChequePayment(request.PaymentAmount, request.PaymentDate, request.ChequeNumber!, request.BankName!, request.Branch!),
            "UPI" => new UPIPayment(request.PaymentAmount, request.PaymentDate, request.TransactionId!, request.RRN!, request.Provider!),
            "BankTransfer" => new BankTransferPayment(request.PaymentAmount, request.PaymentDate, request.ReferenceNumber!, request.BankName!),
            "Card" => new CardPayment(request.PaymentAmount, request.PaymentDate, request.AuthorizationCode!, request.LastFourDigits!, request.Network!),
            _ => throw new ArgumentException($"Invalid PaymentMethodType: {request.PaymentMethodType}")
        };

        // 4. Create FinancialSettlement Aggregate
        // Use a dummy user ID for now if not provided via user context
        var userId = Guid.NewGuid();

        var settlement = new FinancialSettlement(
            request.OrganizationId,
            request.StudentId,
            request.AcademicSessionId,
            request.SettlementRequestId,
            settlementType,
            paymentMethod,
            userId,
            "System",
            "FeeManagement",
            request.ReferenceNumber ?? ""
        );

        settlement.ValidateSettlement(); // Validates the payment method rules
        
        _context.AddFinancialSettlement(settlement);
        await _context.SaveChangesAsync(cancellationToken);

        return settlement.Id;
    }
}

public class CompleteSettlementCommandHandler
{
    private readonly IFeeManagementDbContext _context;
    private readonly ISequenceGenerator<FinancialSettlement> _sequenceGenerator;
    private readonly ISettlementAccountingBridge _accountingBridge;

    public CompleteSettlementCommandHandler(
        IFeeManagementDbContext context, 
        ISequenceGenerator<FinancialSettlement> sequenceGenerator,
        ISettlementAccountingBridge accountingBridge)
    {
        _context = context;
        _sequenceGenerator = sequenceGenerator;
        _accountingBridge = accountingBridge;
    }

    public async Task Handle(CompleteSettlementCommand request, CancellationToken cancellationToken)
    {
        var settlement = await _context.GetFinancialSettlementAsync(request.SettlementId, cancellationToken);
        if (settlement == null) throw new ArgumentException("Financial Settlement not found.");

        if (settlement.Status >= SettlementStatus.Settled)
            return; // Idempotency check on the completion step. If it's already settled, return.

        // Note: Allocation must be done before completion, or we can assume it's already done (Status == Allocated).
        // If it's not Allocated, it means they didn't allocate against any demands, maybe it's purely Advance?
        // Wait, what if there are no demands and the payment is an AdvancePayment?
        // Let's assume if it's Validated, we can allocate empty list to transition it to Allocated.
        if (settlement.Status == SettlementStatus.Validated)
        {
            var strategy = new FifoAllocationStrategy();
            settlement.Allocate(new List<FeeDemand>(), strategy); 
            // Transitions state to Allocated
        }

        // 1. Generate Receipt Number
        var sequenceContext = new SequenceContext(settlement.OrganizationId, settlement.AcademicSessionId);
        var receiptNumber = await _sequenceGenerator.GenerateNextAsync(sequenceContext);

        // 2. Complete Settlement (assigns receipt)
        settlement.CompleteSettlement(receiptNumber, DateOnly.FromDateTime(DateTime.UtcNow));

        // 3. Mark for Posting
        settlement.MarkPostingPending();

        // Save state before calling external systems, to avoid distributed transaction failures
        await _context.SaveChangesAsync(cancellationToken);

        // 4. Send to Accounting Bridge
        var instruction = new SettlementPostingInstruction
        {
            OrganizationId = settlement.OrganizationId,
            AcademicSessionId = settlement.AcademicSessionId,
            CorrelationId = settlement.SettlementRequestId,
            FinancialSettlementId = settlement.Id,
            ReceiptNumber = settlement.Receipt!.ReceiptNumber,
            StudentId = settlement.StudentId,
            TotalAmount = settlement.PaymentMethod.Amount,
            AdvanceAmount = settlement.GetAdvanceAmount(),
            AllocatedAmount = settlement.GetAllocatedAmount(),
            PaymentMethodType = settlement.PaymentMethod.GetType().Name,
            PaymentReference = settlement.PaymentMethod.GetReference(),
            AffectedDemandIds = settlement.Allocations.Select(a => a.FeeDemandId).Distinct().ToList()
        };

        await _accountingBridge.PostSettlementAsync(instruction, cancellationToken);

        // 5. Mark Posted
        settlement.MarkPosted();
        await _context.SaveChangesAsync(cancellationToken);
    }
}
