using FlowPulse.Application.Notifications.Commands.DismissNotification;
using FlowPulse.Application.Notifications.Commands.MarkAsRead;
using FlowPulse.Application.Notifications.Queries.GetUserNotifications;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlowPulse.API.Controllers;

[ApiController]
[Route("api/notifications")]
public sealed class NotificationsController : ControllerBase
{
    private readonly IMediator _mediator;

    public NotificationsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetUserNotifications([FromQuery] string userId, [FromQuery] bool unreadOnly = false, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetUserNotificationsQuery(userId, unreadOnly), cancellationToken);
        return Ok(result);
    }

    [HttpPut("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new MarkAsReadCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Dismiss(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DismissNotificationCommand(id), cancellationToken);
        return NoContent();
    }
}
