using FlowPulse.Application.Common.Interfaces;
using FlowPulse.Domain.Enums;
using FlowPulse.Domain.Events;
using FlowPulse.Infrastructure.Persistence;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace FlowPulse.Infrastructure.BackgroundJobs;

public sealed class WorkflowExecutor : BackgroundService
{
    private readonly WorkflowExecutionQueue _queue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<WorkflowExecutor> _logger;

    public WorkflowExecutor(
        WorkflowExecutionQueue queue,
        IServiceScopeFactory scopeFactory,
        ILogger<WorkflowExecutor> logger)
    {
        _queue = queue;
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            var executionId = await _queue.DequeueAsync(stoppingToken);
            await ProcessExecutionAsync(executionId, stoppingToken);
        }
    }

    private async Task ProcessExecutionAsync(Guid executionId, CancellationToken cancellationToken)
    {
        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var channels = scope.ServiceProvider.GetServices<INotificationChannel>().ToList();

        var execution = await db.WorkflowExecutions.FindAsync([executionId], cancellationToken);
        if (execution is null) return;

        var workflow = await db.Workflows
            .Include(w => w.Steps)
            .FirstOrDefaultAsync(w => w.Id == execution.WorkflowId, cancellationToken);

        if (workflow is null) return;

        execution.Start();
        await db.SaveChangesAsync(cancellationToken);

        var steps = workflow.Steps.OrderBy(s => s.Order).ToList();

        for (int i = execution.CurrentStepIndex; i < steps.Count; i++)
        {
            var step = steps[i];
            var retries = 0;
            var success = false;

            while (!success && retries <= StepRetryPolicy.MaxRetries)
            {
                try
                {
                    if (step.Delay.Value > TimeSpan.Zero)
                    {
                        execution.WaitForDelay();
                        await db.SaveChangesAsync(cancellationToken);
                        await Task.Delay(step.Delay.Value, cancellationToken);
                        execution.Resume();
                    }

                    if (step.Action.ActionType == ActionType.Wait)
                    {
                        success = true;
                    }
                    else
                    {
                        var channel = channels.FirstOrDefault(c => c.SupportedType == step.Action.ActionType);
                        if (channel is not null)
                            await channel.SendAsync(step.Action, cancellationToken);
                        success = true;
                    }

                    execution.AdvanceStep();
                    await db.SaveChangesAsync(cancellationToken);
                }
                catch (Exception ex) when (retries < StepRetryPolicy.MaxRetries)
                {
                    retries++;
                    execution.IncrementRetry();
                    _logger.LogWarning(ex, "Step {StepIndex} failed, retry {Retry}", i, retries);
                    await Task.Delay(StepRetryPolicy.CalculateDelay(retries), cancellationToken);
                }
                catch (Exception ex)
                {
                    execution.Fail(ex.Message);
                    await db.SaveChangesAsync(cancellationToken);
                    _logger.LogError(ex, "Execution {ExecutionId} failed at step {StepIndex}", executionId, i);
                    return;
                }
            }
        }

        execution.Complete();
        await db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Execution {ExecutionId} completed successfully", executionId);
    }
}
