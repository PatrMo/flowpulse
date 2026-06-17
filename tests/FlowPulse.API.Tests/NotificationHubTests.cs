using FluentAssertions;
using Microsoft.AspNetCore.SignalR.Client;

namespace FlowPulse.API.Tests;

public class NotificationHubTests : IAsyncLifetime
{
    private readonly FlowPulseTestFactory _factory = new();
    private HubConnection _connection = null!;

    public async Task InitializeAsync()
    {
        var client = _factory.CreateClient();
        _connection = new HubConnectionBuilder()
            .WithUrl(new Uri(client.BaseAddress!, "/hubs/notifications"), options =>
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
            })
            .Build();

        await _connection.StartAsync();
    }

    public async Task DisposeAsync()
    {
        await _connection.DisposeAsync();
        _factory.Dispose();
    }

    [Fact]
    public void Connection_Starts_Successfully()
    {
        _connection.State.Should().Be(HubConnectionState.Connected);
    }

    [Fact]
    public async Task JoinUserGroup_DoesNotThrow()
    {
        var act = async () => await _connection.InvokeAsync("JoinUserGroup", "user-1");
        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task LeaveUserGroup_DoesNotThrow()
    {
        await _connection.InvokeAsync("JoinUserGroup", "user-1");
        var act = async () => await _connection.InvokeAsync("LeaveUserGroup", "user-1");
        await act.Should().NotThrowAsync();
    }
}
