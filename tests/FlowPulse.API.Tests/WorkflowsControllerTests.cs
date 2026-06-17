using FlowPulse.Infrastructure.Persistence;
using FluentAssertions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace FlowPulse.API.Tests;

public class FlowPulseTestFactory : WebApplicationFactory<Program>
{
    private readonly string _dbName = "TestDb_" + Guid.NewGuid();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<AppDbContext>));
            if (descriptor != null) services.Remove(descriptor);

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase(_dbName));
        });
    }
}

public class WorkflowsControllerTests : IDisposable
{
    private readonly FlowPulseTestFactory _factory;
    private readonly HttpClient _client;

    public WorkflowsControllerTests()
    {
        _factory = new FlowPulseTestFactory();
        _client = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task GetAllWorkflows_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/workflows");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task CreateWorkflow_ReturnsCreated()
    {
        var payload = new
        {
            name = "Test Workflow",
            description = "Integration test",
            triggerType = "Manual",
            steps = new[]
            {
                new { order = 1, description = "Log step", actionType = "Log", configuration = new Dictionary<string, string>(), delayMinutes = 0 }
            }
        };

        var response = await _client.PostAsJsonAsync("/api/workflows", payload);
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }

    [Fact]
    public async Task GetWorkflowById_NotFound_Returns404()
    {
        var response = await _client.GetAsync($"/api/workflows/{Guid.NewGuid()}");
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task CreateThenGet_WorkflowRoundTrip()
    {
        var payload = new
        {
            name = "Round Trip",
            description = "Test",
            triggerType = "Manual",
            steps = new[]
            {
                new { order = 1, description = "Step 1", actionType = "Log", configuration = new Dictionary<string, string>(), delayMinutes = 0 }
            }
        };

        var createResponse = await _client.PostAsJsonAsync("/api/workflows", payload);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var body = await createResponse.Content.ReadAsStringAsync();
        var json = JsonDocument.Parse(body);
        var id = json.RootElement.GetProperty("id").GetString();

        var getResponse = await _client.GetAsync($"/api/workflows/{id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var workflow = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        workflow.GetProperty("name").GetString().Should().Be("Round Trip");
    }
}
