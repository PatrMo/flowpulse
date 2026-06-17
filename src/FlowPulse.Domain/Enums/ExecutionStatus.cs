namespace FlowPulse.Domain.Enums;

public enum ExecutionStatus
{
    Pending,
    Running,
    WaitingForDelay,
    Completed,
    Failed,
    Cancelled
}
