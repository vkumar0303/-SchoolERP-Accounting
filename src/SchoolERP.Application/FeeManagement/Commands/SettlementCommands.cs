using System;
using System.Collections.Generic;

namespace SchoolERP.Application.FeeManagement.Commands;

public record CreateSettlementCommand(
    Guid OrganizationId,
    Guid StudentId,
    Guid AcademicSessionId,
    Guid SettlementRequestId, // For idempotency
    string SettlementType, // FeePayment, AdvancePayment, etc.
    decimal PaymentAmount,
    DateTimeOffset PaymentDate,
    string PaymentMethodType, // Cash, Cheque, UPI, BankTransfer, Card
    string? ChequeNumber = null,
    string? BankName = null,
    string? Branch = null,
    string? TransactionId = null,
    string? RRN = null,
    string? Provider = null,
    string? ReferenceNumber = null,
    string? AuthorizationCode = null,
    string? LastFourDigits = null,
    string? Network = null
);

public record AllocateSettlementCommand(
    Guid SettlementId,
    List<Guid> DemandIds
);

public record CompleteSettlementCommand(
    Guid SettlementId
);
