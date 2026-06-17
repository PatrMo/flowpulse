using FlowPulse.Application.Common.Exceptions;
using FlowPulse.Domain.Interfaces;
using MediatR;

namespace FlowPulse.Application.Notifications.Commands.MarkAsRead;

public sealed class MarkAsReadHandler : IRequestHandler<MarkAsReadCommand>
{
    private readonly INotificationRepository _notifications;

    public MarkAsReadHandler(INotificationRepository notifications)
    {
        _notifications = notifications;
    }

    public async Task Handle(MarkAsReadCommand request, CancellationToken cancellationToken)
    {
        var notification = await _notifications.GetByIdAsync(request.NotificationId, cancellationToken)
            ?? throw new NotFoundException("Notification", request.NotificationId);

        await _notifications.MarkAsReadAsync(request.NotificationId, cancellationToken);
    }
}
