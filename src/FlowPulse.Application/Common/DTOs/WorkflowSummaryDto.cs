using FlowPulse.Domain.Enums;

namespace FlowPulse.Application.Common.DTOs;

public sealed class WorkflowSummaryDto
{
    public Guid Id { get; init; }
    public string Name { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public WorkflowStatus Status { get; init; }
    public TriggerType TriggerType { get; init; }
    public int StepCount { get; init; }
    public DateTime CreatedAt { get; init; }
}
