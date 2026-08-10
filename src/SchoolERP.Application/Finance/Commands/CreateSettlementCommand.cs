using System;
using MediatR;
using SchoolERP.Domain.Finance;

namespace SchoolERP.Application.Finance.Commands;

public class CreateSettlementCommand : IRequest<Guid>
{
    public Guid RequestId { get; set; }
    public Guid OrganizationId { get; set; }
    public Guid StudentId { get; set; }
    public Guid AcademicSessionId { get; set; }
    
    // Abstracting payment details for DTO
    public decimal PaymentAmount { get; set; }
    public DateTime PaymentDate { get; set; }
    public string PaymentMethodType { get; set; } = string.Empty; // Cash, UPI, Cheque, Card, BankTransfer
    
    // Extra details based on type
    public string? ReferenceNumber { get; set; }
    public string? BankName { get; set; }
    public string? Provider { get; set; }
    public string? TransactionId { get; set; }
    public string? BranchName { get; set; }
    public string? ChequeNumber { get; set; }
    public string? AuthorizationCode { get; set; }
    public string? LastFourDigits { get; set; }
    public string? Network { get; set; }
}
