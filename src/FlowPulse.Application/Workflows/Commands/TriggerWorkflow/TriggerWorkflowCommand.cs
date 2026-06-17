using MediatR;

namespace FlowPulse.Application.Workflows.Commands.TriggerWorkflow;

public sealed record TriggerWorkflowCommand(Guid WorkflowId, string TriggeredBy) : IRequest<Guid>;
