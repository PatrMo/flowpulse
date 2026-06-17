namespace FlowPulse.Infrastructure.BackgroundJobs;

public static class StepRetryPolicy
{
    public const int MaxRetries = 3;

    public static TimeSpan CalculateDelay(int retryAttempt) =>
        TimeSpan.FromSeconds(Math.Pow(4, retryAttempt - 1));
}
