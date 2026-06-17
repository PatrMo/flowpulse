namespace FlowPulse.Domain.ValueObjects;

public sealed class DelayDuration : IEquatable<DelayDuration>
{
    public TimeSpan Value { get; }

    private DelayDuration(TimeSpan value) => Value = value;

    public static DelayDuration None() => new(TimeSpan.Zero);

    public static DelayDuration FromMinutes(int minutes)
    {
        if (minutes < 0) throw new ArgumentException("Delay cannot be negative.", nameof(minutes));
        return new(TimeSpan.FromMinutes(minutes));
    }

    public static DelayDuration FromHours(int hours)
    {
        if (hours < 0) throw new ArgumentException("Delay cannot be negative.", nameof(hours));
        return new(TimeSpan.FromHours(hours));
    }

    public bool Equals(DelayDuration? other) => other is not null && Value == other.Value;
    public override bool Equals(object? obj) => obj is DelayDuration d && Equals(d);
    public override int GetHashCode() => Value.GetHashCode();
}
