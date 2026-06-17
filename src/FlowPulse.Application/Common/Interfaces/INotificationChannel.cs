using FlowPulse.Domain.Enums;
using FlowPulse.Domain.ValueObjects;

namespace FlowPulse.Application.Common.Interfaces;

public interface INotificationChannel
{
    ActionType SupportedType { get; }
    Task SendAsync(StepAction action, CancellationToken cancellationToken = default);
}
