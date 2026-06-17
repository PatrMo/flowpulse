namespace FlowPulse.Domain.Entities;

public class Notification : BaseEntity
{
    public string UserId { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public Guid? WorkflowExecutionId { get; private set; }

    private Notification() { }

    public Notification(string userId, string title, string message, Guid? workflowExecutionId = null)
    {
        UserId = userId;
        Title = title;
        Message = message;
        CreatedAt = DateTime.UtcNow;
        WorkflowExecutionId = workflowExecutionId;
    }

    public void MarkAsRead() => IsRead = true;
}
