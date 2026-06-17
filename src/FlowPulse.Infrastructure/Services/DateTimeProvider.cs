using FlowPulse.Application.Common.Interfaces;

namespace FlowPulse.Infrastructure.Services;

public sealed class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}
