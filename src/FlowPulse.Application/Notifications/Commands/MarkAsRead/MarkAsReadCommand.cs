using MediatR;

namespace FlowPulse.Application.Notifications.Commands.MarkAsRead;

public sealed record MarkAsReadCommand(Guid NotificationId) : IRequest;
