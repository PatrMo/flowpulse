using FlowPulse.Domain.ValueObjects;

namespace FlowPulse.Domain.Entities;

public class WorkflowStep : BaseEntity
{
    public Guid WorkflowId { get; private set; }
    public int Order { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public StepAction Action { get; private set; } = null!;
    public DelayDuration Delay { get; private set; } = DelayDuration.None();

    private WorkflowStep() { }

    public WorkflowStep(Guid workflowId, int order, string description, StepAction action, DelayDuration? delay = null)
    {
        WorkflowId = workflowId;
        Order = order;
        Description = description;
        Action = action;
        Delay = delay ?? DelayDuration.None();
    }
}
