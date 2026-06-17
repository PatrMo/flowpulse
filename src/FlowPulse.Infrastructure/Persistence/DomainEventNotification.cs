using FlowPulse.Domain.Events;
using MediatR;

namespace FlowPulse.Infrastructure.Persistence;

public sealed record DomainEventNotification<TDomainEvent>(TDomainEvent DomainEvent) : INotification
    where TDomainEvent : IDomainEvent;
