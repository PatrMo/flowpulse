using FlowPulse.Domain.Enums;

namespace FlowPulse.Domain.ValueObjects;

public sealed class StepAction : IEquatable<StepAction>
{
    public ActionType ActionType { get; }
    public Dictionary<string, string> Configuration { get; }

    public StepAction(ActionType actionType, Dictionary<string, string>? configuration = null)
    {
        ActionType = actionType;
        Configuration = configuration ?? new Dictionary<string, string>();
    }

    public bool Equals(StepAction? other)
    {
        if (other is null) return false;
        if (ActionType != other.ActionType) return false;
        if (Configuration.Count != other.Configuration.Count) return false;
        foreach (var kvp in Configuration)
        {
            if (!other.Configuration.TryGetValue(kvp.Key, out var val) || val != kvp.Value)
                return false;
        }
        return true;
    }

    public override bool Equals(object? obj) => obj is StepAction sa && Equals(sa);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(ActionType);
        foreach (var kvp in Configuration.OrderBy(k => k.Key))
        {
            hash.Add(kvp.Key);
            hash.Add(kvp.Value);
        }
        return hash.ToHashCode();
    }
}
