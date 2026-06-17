using FlowPulse.Application.Common.DTOs;
using FlowPulse.Application.Common.Mappings;
using FlowPulse.Domain.Interfaces;
using MediatR;

namespace FlowPulse.Application.Notifications.Queries.GetUserNotifications;

public sealed class GetUserNotificationsHandler : IRequestHandler<GetUserNotificationsQuery, List<NotificationDto>>
{
    private readonly INotificationRepository _notifications;

    public GetUserNotificationsHandler(INotificationRepository notifications)
    {
        _notifications = notifications;
    }

    public async Task<List<NotificationDto>> Handle(GetUserNotificationsQuery request, CancellationToken cancellationToken)
    {
        var notifications = await _notifications.GetByUserIdAsync(request.UserId, request.UnreadOnly, cancellationToken);
        return notifications.Select(n => n.ToDto()).ToList();
    }
}
