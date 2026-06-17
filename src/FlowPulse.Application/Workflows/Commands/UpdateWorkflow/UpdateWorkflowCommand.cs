using FlowPulse.Domain.Enums;
using MediatR;

namespace FlowPulse.Application.Workflows.Commands.UpdateWorkflow;

public sealed record UpdateWorkflowCommand(
    Guid Id,
    string Name,
    string Description,
    TriggerType TriggerType,
    string? EventName,
    string? CronExpression
) : IRequest;
