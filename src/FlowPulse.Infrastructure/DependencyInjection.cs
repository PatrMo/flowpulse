using FlowPulse.Application.Common.Interfaces;
using FlowPulse.Domain.Interfaces;
using FlowPulse.Infrastructure.BackgroundJobs;
using FlowPulse.Infrastructure.Channels;
using FlowPulse.Infrastructure.Persistence;
using FlowPulse.Infrastructure.Persistence.Repositories;
using FlowPulse.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FlowPulse.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var dbProvider = configuration["DatabaseProvider"] ?? "Sqlite";
        if (dbProvider == "SqlServer")
        {
            services.AddDbContext<AppDbContext>(opts =>
                opts.UseSqlServer(configuration.GetConnectionString("SqlServer")));
        }
        else
        {
            services.AddDbContext<AppDbContext>(opts =>
                opts.UseSqlite(configuration.GetConnectionString("Sqlite") ?? "Data Source=flowpulse.db"));
        }

        services.AddScoped<IWorkflowRepository, WorkflowRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IWorkflowExecutionRepository, WorkflowExecutionRepository>();
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        services.AddSingleton<WorkflowExecutionQueue>();
        services.AddHostedService<WorkflowExecutor>();

        services.AddHttpClient<WebhookChannel>();
        services.AddHttpClient<SlackChannel>();
        services.AddTransient<INotificationChannel, EmailChannel>();
        services.AddTransient<INotificationChannel, WebhookChannel>();
        services.AddTransient<INotificationChannel, SlackChannel>();

        return services;
    }
}
