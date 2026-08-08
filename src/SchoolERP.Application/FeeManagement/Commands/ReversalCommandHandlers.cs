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

public class CancelSettlementCommandHandler
{
    private readonly IFeeManagementDbContext _context;

    public CancelSettlementCommandHandler(IFeeManagementDbContext context)
    {
        _context = context;
    }

    public async Task Handle(CancelSettlementCommand request, CancellationToken cancellationToken)
    {
        var settlement = await _context.GetFinancialSettlementAsync(request.SettlementId, cancellationToken);
        if (settlement == null) throw new ArgumentException("Financial Settlement not found.");

        if (settlement.Status == SettlementStatus.Voided)
            return; // Idempotency

        // Fetch affected demands to unallocate
        var affectedDemandIds = settlement.Allocations.Select(a => a.FeeDemandId).Distinct();
        var demands = await _context.GetFeeDemandsByIdsAsync(affectedDemandIds, cancellationToken);

        settlement.VoidSettlement(demands, request.Reason);
        await _context.SaveChangesAsync(cancellationToken);
    }
}

public class ReverseSettlementCommandHandler
{
    private readonly IFeeManagementDbContext _context;
    private readonly ISequenceGenerator<FinancialSettlement> _sequenceGenerator;
    private readonly ISettlementAccountingBridge _accountingBridge;

    public ReverseSettlementCommandHandler(
        IFeeManagementDbContext context,
        ISequenceGenerator<FinancialSettlement> sequenceGenerator,
        ISettlementAccountingBridge accountingBridge)
    {
        _context = context;
        _sequenceGenerator = sequenceGenerator;
        _accountingBridge = accountingBridge;
    }

    public async Task<Guid> Handle(ReverseSettlementCommand request, CancellationToken cancellationToken)
    {
        // 1. Idempotency Check
        var existingReversal = await _context.GetFinancialSettlementByRequestIdAsync(request.ReversalRequestId, cancellationToken);
        if (existingReversal != null)
        {
            return existingReversal.Id;
        }

        var original = await _context.GetFinancialSettlementAsync(request.OriginalSettlementId, cancellationToken);
        if (original == null) throw new ArgumentException("Original Settlement not found.");

        if (original.Status != SettlementStatus.Posted)
            throw new InvalidOperationException("Can only reverse posted settlements.");
        if (original.IsReversal)
            throw new InvalidOperationException("Cannot reverse a reversal settlement.");
        
        // Prevent double reversal
        var existingReversalsForOriginal = await _context.GetFinancialSettlementsByOriginalIdAsync(original.Id, cancellationToken);
        if (existingReversalsForOriginal.Any())
            throw new InvalidOperationException("Original settlement has already been reversed or refunded.");

        // Mirror payment method
        var amount = -Math.Abs(original.PaymentMethod.Amount);
        PaymentMethod negativePaymentMethod = original.PaymentMethod switch
        {
            CashPayment c => new CashPayment(amount, DateTimeOffset.UtcNow),
            ChequePayment c => new ChequePayment(amount, DateTimeOffset.UtcNow, c.ChequeNumber, c.BankName, c.Branch),
            UPIPayment c => new UPIPayment(amount, DateTimeOffset.UtcNow, c.TransactionId, c.RRN, c.Provider),
            BankTransferPayment c => new BankTransferPayment(amount, DateTimeOffset.UtcNow, c.ReferenceNumber, c.BankName),
            CardPayment c => new CardPayment(amount, DateTimeOffset.UtcNow, c.AuthorizationCode, c.LastFourDigits, c.Network),
            _ => throw new ArgumentException("Unknown payment method type")
        };

        var reversal = FinancialSettlement.CreateReversal(original, request.ReversalRequestId, negativePaymentMethod, request.Reason, request.UserId);
        
        reversal.ValidateSettlement();

        // Reverse allocations
        var demands = await _context.GetFeeDemandsByIdsAsync(original.Allocations.Select(a => a.FeeDemandId).Distinct(), cancellationToken);
        
        // Custom strategy for reversal: mirror exact allocations as negative
        reversal.AllocateReversal(demands, original.Allocations);

        // Complete Reversal
        var sequenceContext = new SequenceContext(reversal.OrganizationId, reversal.AcademicSessionId);
        var receiptNumber = await _sequenceGenerator.GenerateNextAsync(sequenceContext);
        reversal.CompleteSettlement(receiptNumber, DateOnly.FromDateTime(DateTime.UtcNow));
        reversal.MarkPostingPending();

        _context.AddFinancialSettlement(reversal);
        original.MarkReversed(request.Reason, reversal.Id); // Event dispatched here

        await _context.SaveChangesAsync(cancellationToken);

        // Accounting Instruction
        var instruction = new SettlementReversalInstruction(
            request.ReversalRequestId,
            original.Id,
            reversal.PaymentMethod.Amount, // Negative amount
            reversal.PaymentMethod.GetType().Name,
            reversal.PaymentMethod.GetReference(),
            DateTimeOffset.UtcNow,
            reversal.Allocations.Select(a => new ReversalAllocationInstruction(a.FeeDemandId, a.AllocatedAmount, "REV")).ToList()
        );

        await _accountingBridge.PostReversalAsync(instruction, cancellationToken);

        reversal.MarkPosted();
        await _context.SaveChangesAsync(cancellationToken);

        return reversal.Id;
    }
}

public class ProcessRefundCommandHandler
{
    private readonly IFeeManagementDbContext _context;
    private readonly ISequenceGenerator<FinancialSettlement> _sequenceGenerator;
    private readonly ISettlementAccountingBridge _accountingBridge;

    public ProcessRefundCommandHandler(
        IFeeManagementDbContext context,
        ISequenceGenerator<FinancialSettlement> sequenceGenerator,
        ISettlementAccountingBridge accountingBridge)
    {
        _context = context;
        _sequenceGenerator = sequenceGenerator;
        _accountingBridge = accountingBridge;
    }

    public async Task<Guid> Handle(ProcessRefundCommand request, CancellationToken cancellationToken)
    {
        var existingRefund = await _context.GetFinancialSettlementByRequestIdAsync(request.RefundRequestId, cancellationToken);
        if (existingRefund != null) return existingRefund.Id;

        var original = await _context.GetFinancialSettlementAsync(request.OriginalSettlementId, cancellationToken);
        if (original == null) throw new ArgumentException("Original Settlement not found.");

        if (original.Status != SettlementStatus.Posted)
            throw new InvalidOperationException("Can only refund posted settlements.");

        if (request.RefundAmount <= 0)
            throw new ArgumentException("Refund amount must be greater than zero.");

        // Validate refund limits
        var existingReversalsForOriginal = await _context.GetFinancialSettlementsByOriginalIdAsync(original.Id, cancellationToken);
        var totalRefunded = existingReversalsForOriginal.Sum(r => Math.Abs(r.PaymentMethod.Amount));
        
        if (totalRefunded + request.RefundAmount > original.PaymentMethod.Amount)
            throw new InvalidOperationException($"Cannot refund more than the original amount. Original: {original.PaymentMethod.Amount}, Refunded: {totalRefunded}, Requested: {request.RefundAmount}");

        // Create negative payment method for refund
        var amount = -request.RefundAmount;
        PaymentMethod negativePaymentMethod = original.PaymentMethod switch
        {
            CashPayment c => new CashPayment(amount, DateTimeOffset.UtcNow),
            ChequePayment c => new ChequePayment(amount, DateTimeOffset.UtcNow, c.ChequeNumber, c.BankName, c.Branch),
            UPIPayment c => new UPIPayment(amount, DateTimeOffset.UtcNow, c.TransactionId, c.RRN, c.Provider),
            BankTransferPayment c => new BankTransferPayment(amount, DateTimeOffset.UtcNow, c.ReferenceNumber, c.BankName),
            CardPayment c => new CardPayment(amount, DateTimeOffset.UtcNow, c.AuthorizationCode, c.LastFourDigits, c.Network),
            _ => throw new ArgumentException("Unknown payment method type")
        };

        var refund = FinancialSettlement.CreateReversal(original, request.RefundRequestId, negativePaymentMethod, request.Reason, request.UserId);
        refund.ValidateSettlement();

        // For refund, since it can be partial, we'll just proportion the refund across allocations
        var demands = await _context.GetFeeDemandsByIdsAsync(original.Allocations.Select(a => a.FeeDemandId).Distinct(), cancellationToken);
        refund.AllocateRefund(demands, request.RefundAmount, original.Allocations);

        var sequenceContext = new SequenceContext(refund.OrganizationId, refund.AcademicSessionId);
        var receiptNumber = await _sequenceGenerator.GenerateNextAsync(sequenceContext);
        refund.CompleteSettlement(receiptNumber, DateOnly.FromDateTime(DateTime.UtcNow));
        refund.MarkPostingPending();

        _context.AddFinancialSettlement(refund);
        
        // Only mark original as reversed if fully refunded
        if (totalRefunded + request.RefundAmount == original.PaymentMethod.Amount)
        {
            original.MarkReversed(request.Reason, refund.Id);
        }

        await _context.SaveChangesAsync(cancellationToken);

        var instruction = new SettlementReversalInstruction(
            request.RefundRequestId,
            original.Id,
            refund.PaymentMethod.Amount,
            refund.PaymentMethod.GetType().Name,
            refund.PaymentMethod.GetReference(),
            DateTimeOffset.UtcNow,
            refund.Allocations.Select(a => new ReversalAllocationInstruction(a.FeeDemandId, a.AllocatedAmount, "REF")).ToList()
        );

        await _accountingBridge.PostReversalAsync(instruction, cancellationToken);

        refund.MarkPosted();
        await _context.SaveChangesAsync(cancellationToken);

        return refund.Id;
    }
}
