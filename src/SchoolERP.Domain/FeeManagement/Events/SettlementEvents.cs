using System;
using SchoolERP.Domain.Shared;

namespace SchoolERP.Domain.FeeManagement.Events;

public record SettlementCreatedEvent(Guid SettlementId) : IDomainEvent;
public record SettlementCompletedEvent(Guid SettlementId) : IDomainEvent;
public record SettlementPostedEvent(Guid SettlementId) : IDomainEvent;
public record SettlementVoidedEvent(Guid SettlementId) : IDomainEvent;
