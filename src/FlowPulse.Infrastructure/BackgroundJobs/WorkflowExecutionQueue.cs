using System.Threading.Channels;

namespace FlowPulse.Infrastructure.BackgroundJobs;

public sealed class WorkflowExecutionQueue
{
    private readonly Channel<Guid> _channel = Channel.CreateUnbounded<Guid>();

    public async ValueTask QueueAsync(Guid executionId, CancellationToken cancellationToken = default) =>
        await _channel.Writer.WriteAsync(executionId, cancellationToken);

    public async ValueTask<Guid> DequeueAsync(CancellationToken cancellationToken = default) =>
        await _channel.Reader.ReadAsync(cancellationToken);
}
