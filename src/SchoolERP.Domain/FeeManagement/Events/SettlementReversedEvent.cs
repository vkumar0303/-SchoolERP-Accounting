using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement.Events;

public record SettlementReversedEvent(Guid SettlementId, Guid ReversalSettlementId) : IDomainEvent;
