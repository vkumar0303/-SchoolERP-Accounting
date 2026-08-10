using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.EntityFrameworkCore;
using SchoolERP.Application.Finance.Contracts;
using SchoolERP.Application.Finance.Interfaces;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Finance;
using SchoolERP.Domain.FeeManagement;

namespace SchoolERP.Application.Finance.Commands;

public class CompleteSettlementCommandHandler : IRequestHandler<CompleteSettlementCommand>
{
    private readonly IFinanceDbContext _financeDbContext;
    private readonly IFeeManagementDbContext _feeDbContext;
    private readonly IReceiptNumberGenerator _receiptNumberGenerator;
    private readonly ISettlementAccountingBridge _accountingBridge;

    public CompleteSettlementCommandHandler(
        IFinanceDbContext financeDbContext,
        IFeeManagementDbContext feeDbContext,
        IReceiptNumberGenerator receiptNumberGenerator,
        ISettlementAccountingBridge accountingBridge)
    {
        _financeDbContext = financeDbContext;
        _feeDbContext = feeDbContext;
        _receiptNumberGenerator = receiptNumberGenerator;
        _accountingBridge = accountingBridge;
    }

    public async Task Handle(CompleteSettlementCommand request, CancellationToken cancellationToken)
    {
        var settlement = await _financeDbContext.FinanceSettlements
            .Include(s => s.Allocations)
            .SingleOrDefaultAsync(x => x.Id == request.SettlementId, cancellationToken);

        if (settlement == null)
            throw new Exception("Settlement not found");

        if (settlement.Status == SchoolERP.Domain.Finance.SettlementStatus.Completed)
            return; // Idempotency check on completion step

        if (settlement.Status != SchoolERP.Domain.Finance.SettlementStatus.Validated)
            throw new Exception($"Cannot complete settlement in status {settlement.Status}. Must be Validated.");

        // 1. Fetch Demands for allocation
        var outstandingDemands = await _feeDbContext.GetOutstandingDemandsForStudentAsync(
            settlement.StudentId, 
            settlement.AcademicSessionId, 
            cancellationToken);

        // Map FeeDemands to IDemand for the Finance strategy
        var demandAdapters = outstandingDemands.Select(d => new DemandAdapter(d)).ToList();

        // 2. Transaction Boundary
        using var transaction = await _financeDbContext.Database.BeginTransactionAsync(cancellationToken);

        // 3. Allocate
        var strategy = new SchoolERP.Domain.Finance.FifoAllocationStrategy();
        settlement.Allocate(strategy, demandAdapters);

        // Update the legacy FeeDemands to reflect the payments (preserving legacy compatibility)
        foreach (var alloc in settlement.Allocations)
        {
            var targetDemand = outstandingDemands.Single(d => d.Id == alloc.DemandId);
            targetDemand.RecordPayment(new SchoolERP.Domain.Shared.Money(alloc.AllocatedAmount, targetDemand.BaseAmount.Currency));
        }

        // 4. Complete and Generate Receipt
        var receiptNumber = await _receiptNumberGenerator.GenerateAsync(settlement.OrganizationId, settlement.AcademicSessionId);
        settlement.Complete(receiptNumber);

        // Save Finance and FeeManagement state atomically
        await _financeDbContext.SaveChangesAsync(cancellationToken);
        await _feeDbContext.SaveChangesAsync(cancellationToken);

        // 5. Build Accounting Posting Request
        var postingRequest = new SchoolERP.Application.Finance.Contracts.AccountingPostingRequest
        {
            SourceModule = "Finance",
            SourceReference = settlement.ReceiptNumber!,
            OrganizationId = settlement.OrganizationId,
            AcademicSessionId = settlement.AcademicSessionId,
            CorrelationId = settlement.SettlementRequestId,
            Lines = new List<PostingLine>() // In a real system, map the lines based on allocations + unallocated advance
        };

        // Trigger Accounting
        await _accountingBridge.PostSettlementAsync(postingRequest, cancellationToken);

        // 6. Commit
        await transaction.CommitAsync(cancellationToken);
    }

    private class DemandAdapter : IDemand
    {
        private readonly FeeDemand _feeDemand;
        public DemandAdapter(FeeDemand feeDemand) => _feeDemand = feeDemand;
        
        public Guid Id => _feeDemand.Id;
        public decimal OutstandingAmount => _feeDemand.GetOutstandingAmount().Amount;
        public DateTime DueDate => _feeDemand.DueDate.ToDateTime(new TimeOnly(0, 0));
    }
}
