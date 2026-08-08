using System;
using System.Collections.Generic;

namespace SchoolERP.Application.FeeManagement.DTOs;

public record SettlementReversalInstruction(
    Guid CorrelationId,
    Guid OriginalSettlementId,
    decimal ReversalAmount,
    string PaymentMethodType,
    string PaymentReference,
    DateTimeOffset TransactionDate,
    List<ReversalAllocationInstruction> Allocations
);

public record ReversalAllocationInstruction(
    Guid FeeDemandId,
    decimal ReversalAmount,
    string AccountMappingCode
);
