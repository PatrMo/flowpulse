using FlowPulse.Application.Common.Interfaces;
using FlowPulse.Domain.Enums;
using FlowPulse.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace FlowPulse.Infrastructure.Channels;

public sealed class EmailChannel : INotificationChannel
{
    private readonly ILogger<EmailChannel> _logger;

    public ActionType SupportedType => ActionType.SendEmail;

    public EmailChannel(ILogger<EmailChannel> logger)
    {
        _logger = logger;
    }

    public async Task SendAsync(StepAction action, CancellationToken cancellationToken = default)
    {
        action.Configuration.TryGetValue("to", out var to);
        action.Configuration.TryGetValue("subject", out var subject);
        action.Configuration.TryGetValue("body", out var body);
        action.Configuration.TryGetValue("smtpHost", out var host);
        action.Configuration.TryGetValue("smtpPort", out var portStr);
        action.Configuration.TryGetValue("from", out var from);

        if (string.IsNullOrEmpty(to) || string.IsNullOrEmpty(host))
        {
            _logger.LogWarning("Email channel skipped: missing 'to' or 'smtpHost' configuration.");
            return;
        }

        int.TryParse(portStr, out var port);
        if (port == 0) port = 587;

        using var client = new SmtpClient(host, port);
        client.EnableSsl = true;
        client.DeliveryMethod = SmtpDeliveryMethod.Network;

        var mail = new MailMessage(from ?? "noreply@flowpulse.dev", to, subject ?? "(no subject)", body ?? string.Empty);
        await client.SendMailAsync(mail, cancellationToken);
        _logger.LogInformation("Email sent to {To}", to);
    }
}
