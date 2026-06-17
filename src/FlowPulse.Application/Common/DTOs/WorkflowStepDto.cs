using FlowPulse.Domain.Enums;

namespace FlowPulse.Application.Common.DTOs;

public sealed class WorkflowStepDto
{
    public Guid Id { get; init; }
    public int Order { get; init; }
    public string Description { get; init; } = string.Empty;
    public ActionType ActionType { get; init; }
    public Dictionary<string, string> Configuration { get; init; } = [];
    public double DelayMinutes { get; init; }
}
