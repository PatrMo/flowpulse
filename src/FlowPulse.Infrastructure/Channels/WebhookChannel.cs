using FlowPulse.Application.Common.Interfaces;
using FlowPulse.Domain.Enums;
using FlowPulse.Domain.ValueObjects;
using Microsoft.Extensions.Logging;
using System.Text;
using System.Text.Json;

namespace FlowPulse.Infrastructure.Channels;

public sealed class WebhookChannel : INotificationChannel
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<WebhookChannel> _logger;

    public ActionType SupportedType => ActionType.SendWebhook;

    public WebhookChannel(HttpClient httpClient, ILogger<WebhookChannel> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task SendAsync(StepAction action, CancellationToken cancellationToken = default)
    {
        action.Configuration.TryGetValue("url", out var url);

        if (string.IsNullOrEmpty(url))
        {
            _logger.LogWarning("Webhook channel skipped: missing 'url' configuration.");
            return;
        }

        var payload = JsonSerializer.Serialize(action.Configuration);
        var content = new StringContent(payload, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync(url, content, cancellationToken);
        response.EnsureSuccessStatusCode();
        _logger.LogInformation("Webhook sent to {Url}", url);
    }
}
