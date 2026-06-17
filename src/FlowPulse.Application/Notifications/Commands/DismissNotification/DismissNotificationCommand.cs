using MediatR;

namespace FlowPulse.Application.Notifications.Commands.DismissNotification;

public sealed record DismissNotificationCommand(Guid NotificationId) : IRequest;
