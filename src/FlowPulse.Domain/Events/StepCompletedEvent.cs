namespace FlowPulse.Domain.Events;

public sealed record StepCompletedEvent(Guid ExecutionId, int StepIndex, string ActionType) : IDomainEvent;
