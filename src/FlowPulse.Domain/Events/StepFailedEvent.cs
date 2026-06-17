namespace FlowPulse.Domain.Events;

public sealed record StepFailedEvent(Guid ExecutionId, int StepIndex, string ErrorMessage) : IDomainEvent;
