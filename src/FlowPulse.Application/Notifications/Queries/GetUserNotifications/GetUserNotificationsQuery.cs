using FlowPulse.Application.Common.DTOs;
using MediatR;

namespace FlowPulse.Application.Notifications.Queries.GetUserNotifications;

public sealed record GetUserNotificationsQuery(string UserId, bool UnreadOnly = false) : IRequest<List<NotificationDto>>;
