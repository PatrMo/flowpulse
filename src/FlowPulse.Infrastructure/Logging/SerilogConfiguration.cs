using Microsoft.Extensions.Hosting;
using Serilog;

namespace FlowPulse.Infrastructure.Logging;

public static class SerilogConfiguration
{
    public static IHostBuilder AddSerilogLogging(this IHostBuilder hostBuilder)
    {
        return hostBuilder.UseSerilog((context, services, configuration) =>
        {
            configuration
                .ReadFrom.Configuration(context.Configuration)
                .ReadFrom.Services(services)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File("logs/flowpulse-.txt", rollingInterval: RollingInterval.Day);
        });
    }
}
