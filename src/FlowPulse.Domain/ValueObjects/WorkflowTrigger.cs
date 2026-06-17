using FlowPulse.Domain.Enums;

namespace FlowPulse.Domain.ValueObjects;

public sealed class WorkflowTrigger : IEquatable<WorkflowTrigger>
{
    public TriggerType TriggerType { get; }
    public string? EventName { get; }
    public string? CronExpression { get; }

    public WorkflowTrigger(TriggerType triggerType, string? eventName = null, string? cronExpression = null)
    {
        TriggerType = triggerType;
        EventName = eventName;
        CronExpression = cronExpression;
    }

    public bool Equals(WorkflowTrigger? other) =>
        other is not null &&
        TriggerType == other.TriggerType &&
        EventName == other.EventName &&
        CronExpression == other.CronExpression;

    public override bool Equals(object? obj) => obj is WorkflowTrigger wt && Equals(wt);
    public override int GetHashCode() => HashCode.Combine(TriggerType, EventName, CronExpression);
}
