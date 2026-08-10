using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using SchoolERP.Domain.Finance;
using SchoolERP.Domain.FeeManagement;
using SchoolERP.Application.Interfaces;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Application.Finance.Commands;

public class CompleteSettlementCommandHandler : IRequestHandler<CompleteSettlementCommand, AccountingPostingRequest>
{
    private readonly IFeeManagementDbContext _feeDbContext;
    private readonly ISequenceGenerator<FinancialSettlement> _sequenceGenerator;

    public CompleteSettlementCommandHandler(
        IFeeManagementDbContext feeDbContext,
        ISequenceGenerator<FinancialSettlement> sequenceGenerator)
    {
        _feeDbContext = feeDbContext;
        _sequenceGenerator = sequenceGenerator;
    }

    public async Task<AccountingPostingRequest> Handle(CompleteSettlementCommand request, CancellationToken cancellationToken)
    {
        var settlement = await _feeDbContext.GetFinancialSettlementAsync(request.SettlementId, cancellationToken);
        if (settlement == null)
            throw new Exception("Settlement not found");

        if (settlement.Status != SchoolERP.Domain.Finance.SettlementStatus.Validated)
            throw new Exception($"Cannot complete settlement in status {settlement.Status}. Must be Validated.");

        var allDemands = await _feeDbContext.GetOutstandingDemandsForStudentAsync(settlement.StudentId, settlement.AcademicSessionId, cancellationToken);
        
        var outstandingDemands = allDemands
            .Where(d => d.GetOutstandingAmount().Amount > 0)
            .Select(d => new DemandAdapter(d))
            .ToList();

        var strategy = new FifoAllocationStrategy();
        
        // This will allocate the money and update the FinancialSettlement object
        settlement.Allocate(strategy, outstandingDemands);

        // Update the actual FeeDemands
        foreach (var allocation in settlement.Allocations)
        {
            var demand = allDemands.First(d => d.Id == allocation.DemandId);
            demand.RecordPayment(new Money(allocation.AllocatedAmount, demand.BaseAmount.Currency));
            // FeeDemand is tracked by EF, so it will be updated on SaveChanges
        }

        var context = new SequenceContext(Guid.Empty, settlement.AcademicSessionId); // Need OrganizationId in real scenario
        var receiptNumber = await _sequenceGenerator.GenerateNextAsync(context);
        settlement.CompleteSettlement(receiptNumber);

        await _feeDbContext.SaveChangesAsync(cancellationToken);

        // Generate Accounting Posting Request
        var postingEntries = new List<AccountingPostingEntry>();
        
        // Debit the bank/cash account
        postingEntries.Add(new AccountingPostingEntry 
        { 
            LedgerAccountId = Guid.Empty, 
            Amount = settlement.TotalAmount, 
            Description = $"Receipt {receiptNumber}" 
        });

        // Credit the fee income or receivables
        postingEntries.Add(new AccountingPostingEntry 
        { 
            LedgerAccountId = Guid.Empty, 
            Amount = -settlement.TotalAmount, 
            Description = $"Receipt {receiptNumber}" 
        });

        return new AccountingPostingRequest(receiptNumber, postingEntries);
    }

    private class DemandAdapter : IDemand
    {
        private readonly FeeDemand _feeDemand;
        public DemandAdapter(FeeDemand feeDemand) => _feeDemand = feeDemand;

        public Guid Id => _feeDemand.Id;
        public decimal OutstandingAmount => _feeDemand.GetOutstandingAmount().Amount;
        public DateTime DueDate => _feeDemand.DueDate.ToDateTime(TimeOnly.MinValue);
    }
}
