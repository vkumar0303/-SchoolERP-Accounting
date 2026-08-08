using System;
using System.Collections.Generic;

namespace SchoolERP.Application.FeeManagement.DTOs;

public record SettlementPostingInstruction
{
    public Guid OrganizationId { get; init; }
    public Guid AcademicSessionId { get; init; }
    public Guid CorrelationId { get; init; } // Equals SettlementRequestId
    public Guid FinancialSettlementId { get; init; }
    public required string ReceiptNumber { get; init; }
    public Guid StudentId { get; init; }
    public decimal TotalAmount { get; init; }
    public decimal AdvanceAmount { get; init; }
    public decimal AllocatedAmount { get; init; }
    
    public required string PaymentMethodType { get; init; }
    public required string PaymentReference { get; init; }
    
    // In a real system, you might include the list of specific demands,
    // but the accounting bridge will map to generic Fee Income / Receivable / Cash accounts.
    public List<Guid> AffectedDemandIds { get; init; } = new();
}
