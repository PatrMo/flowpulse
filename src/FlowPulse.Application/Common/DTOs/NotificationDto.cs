namespace FlowPulse.Application.Common.DTOs;

public sealed class NotificationDto
{
    public Guid Id { get; init; }
    public string UserId { get; init; } = string.Empty;
    public string Title { get; init; } = string.Empty;
    public string Message { get; init; } = string.Empty;
    public bool IsRead { get; init; }
    public DateTime CreatedAt { get; init; }
    public Guid? WorkflowExecutionId { get; init; }
}
