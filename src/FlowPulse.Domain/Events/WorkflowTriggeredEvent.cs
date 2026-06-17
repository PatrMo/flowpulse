namespace FlowPulse.Domain.Events;

public sealed record WorkflowTriggeredEvent(Guid WorkflowId, Guid ExecutionId, string TriggeredBy) : IDomainEvent;
