using FlowPulse.Application.Common.Interfaces;
using FlowPulse.Domain.Enums;
using FlowPulse.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace FlowPulse.Infrastructure.Channels;

public sealed class SlackChannel : INotificationChannel
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<SlackChannel> _logger;

    public ActionType SupportedType => ActionType.SendSlack;

    public SlackChannel(HttpClient httpClient, ILogger<SlackChannel> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task SendAsync(StepAction action, CancellationToken cancellationToken = default)
    {
        action.Configuration.TryGetValue("webhookUrl", out var webhookUrl);
        action.Configuration.TryGetValue("message", out var message);

        if (string.IsNullOrEmpty(webhookUrl))
        {
            _logger.LogWarning("Slack channel skipped: missing 'webhookUrl' configuration.");
            return;
        }

        var payload = JsonSerializer.Serialize(new { text = message ?? string.Empty });
        var content = new StringContent(payload, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(webhookUrl, content, cancellationToken);
        response.EnsureSuccessStatusCode();
        _logger.LogInformation("Slack message sent");
    }
}
