using FlowPulse.Domain.Enums;

namespace FlowPulse.Domain.Entities;

public class WorkflowExecution : BaseEntity
{
    public Guid WorkflowId { get; private set; }
    public string TriggeredBy { get; private set; } = string.Empty;
    public ExecutionStatus Status { get; private set; } = ExecutionStatus.Pending;
    public DateTime StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public int CurrentStepIndex { get; private set; }
    public string? ErrorMessage { get; private set; }
    public int RetryCount { get; private set; }

    private WorkflowExecution() { }

    public WorkflowExecution(Guid workflowId, string triggeredBy)
    {
        WorkflowId = workflowId;
        TriggeredBy = triggeredBy;
        StartedAt = DateTime.UtcNow;
    }

    public void Start() => Status = ExecutionStatus.Running;

    public void AdvanceStep() => CurrentStepIndex++;

    public void WaitForDelay() => Status = ExecutionStatus.WaitingForDelay;

    public void Resume() => Status = ExecutionStatus.Running;

    public void Complete()
    {
        Status = ExecutionStatus.Completed;
        CompletedAt = DateTime.UtcNow;
    }

    public void Fail(string errorMessage)
    {
        Status = ExecutionStatus.Failed;
        ErrorMessage = errorMessage;
        CompletedAt = DateTime.UtcNow;
    }

    public void Cancel()
    {
        Status = ExecutionStatus.Cancelled;
        CompletedAt = DateTime.UtcNow;
    }

    public void IncrementRetry() => RetryCount++;
}
