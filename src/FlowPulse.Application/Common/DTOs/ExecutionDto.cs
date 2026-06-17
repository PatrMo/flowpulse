using FlowPulse.Domain.Enums;

namespace FlowPulse.Application.Common.DTOs;

public sealed class ExecutionDto
{
    public Guid Id { get; init; }
    public Guid WorkflowId { get; init; }
    public string TriggeredBy { get; init; } = string.Empty;
    public ExecutionStatus Status { get; init; }
    public DateTime StartedAt { get; init; }
    public DateTime? CompletedAt { get; init; }
    public int CurrentStepIndex { get; init; }
    public string? ErrorMessage { get; init; }
    public int RetryCount { get; init; }
}
