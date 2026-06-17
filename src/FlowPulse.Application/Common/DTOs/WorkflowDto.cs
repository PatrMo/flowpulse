using FlowPulse.Domain.Enums;

namespace FlowPulse.Application.Common.DTOs;

public sealed class WorkflowDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public WorkflowStatus Status { get; init; }
    public TriggerType TriggerType { get; init; }
    public string? EventName { get; init; }
    public string? CronExpression { get; init; }
    public DateTime CreatedAt { get; init; }
    public DateTime? UpdatedAt { get; init; }
    public List<WorkflowStepDto> Steps { get; init; } = [];
}
