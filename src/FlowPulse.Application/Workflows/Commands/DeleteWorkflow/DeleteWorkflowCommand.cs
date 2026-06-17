using MediatR;

namespace FlowPulse.Application.Workflows.Commands.DeleteWorkflow;

public sealed record DeleteWorkflowCommand(Guid Id) : IRequest;
