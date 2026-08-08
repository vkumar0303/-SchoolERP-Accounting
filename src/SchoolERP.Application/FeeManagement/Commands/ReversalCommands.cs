using MediatR;
using SchoolERP.Domain.FeeManagement;
using System;

namespace SchoolERP.Application.FeeManagement.Commands;

public record CancelSettlementCommand(Guid SettlementId, ReversalReason Reason) : IRequest;

public record ReverseSettlementCommand(
    Guid OriginalSettlementId, 
    Guid ReversalRequestId,
    ReversalReason Reason,
    Guid UserId) : IRequest;

public record ProcessRefundCommand(
    Guid OriginalSettlementId,
    Guid RefundRequestId,
    decimal RefundAmount,
    ReversalReason Reason,
    Guid UserId) : IRequest;
