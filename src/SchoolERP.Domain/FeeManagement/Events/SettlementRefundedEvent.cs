using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement.Events;

public record SettlementRefundedEvent(Guid SettlementId, Guid RefundSettlementId) : IDomainEvent;
