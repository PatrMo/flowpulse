using FlowPulse.Application.Common.Exceptions;
using FlowPulse.Domain.Interfaces;
using MediatR;

namespace FlowPulse.Application.Notifications.Commands.DismissNotification;

public sealed class DismissNotificationHandler : IRequestHandler<DismissNotificationCommand>
{
    private readonly INotificationRepository _notifications;

    public DismissNotificationHandler(INotificationRepository notifications)
    {
        _notifications = notifications;
    }

    public async Task Handle(DismissNotificationCommand request, CancellationToken cancellationToken)
    {
        var notification = await _notifications.GetByIdAsync(request.NotificationId, cancellationToken)
            ?? throw new NotFoundException("Notification", request.NotificationId);

        await _notifications.DeleteAsync(notification, cancellationToken);
    }
}
