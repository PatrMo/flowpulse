using FlowPulse.Domain.Enums;
using MediatR;

namespace FlowPulse.Application.Workflows.Commands.CreateWorkflow;

public sealed record CreateWorkflowCommand(
    string Name,
    string Description,
    TriggerType TriggerType,
    string? EventName,
    string? CronExpression,
    List<CreateWorkflowStepDto> Steps
) : IRequest<Guid>;

public sealed record CreateWorkflowStepDto(
    int Order,
    string Description,
    ActionType ActionType,
    Dictionary<string, string> Configuration,
    int DelayMinutes
);
