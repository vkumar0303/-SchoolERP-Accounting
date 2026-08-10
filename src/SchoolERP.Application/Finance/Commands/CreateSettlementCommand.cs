using System;
using MediatR;

namespace SchoolERP.Application.Finance.Commands;

public class CreateSettlementCommand : IRequest<Guid>
{
    public Guid RequestId { get; set; }
    public Guid StudentId { get; set; }
    public Guid AcademicSessionId { get; set; }
    
    // Payment info
    public string PaymentMethodType { get; set; } = string.Empty; // Cash, UPI, Card, BankTransfer, Cheque
    public decimal Amount { get; set; }
    
    // UPI
    public string? UPITransactionId { get; set; }
    public string? UPINumber { get; set; }

    // Card
    public string? CardNetwork { get; set; }
    public string? Last4Digits { get; set; }
    public string? CardTransactionId { get; set; }

    // Bank / Cheque
    public string? BankName { get; set; }
    public string? BankTransactionOrChequeNumber { get; set; }
    public DateOnly? InstrumentDate { get; set; }
}
