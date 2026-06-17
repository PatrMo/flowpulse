using FlowPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlowPulse.Infrastructure.Persistence.Configurations;

public class WorkflowStepConfiguration : IEntityTypeConfiguration<WorkflowStep>
{
    public void Configure(EntityTypeBuilder<WorkflowStep> builder)
    {
        builder.HasKey(s => s.Id);
        builder.Property(s => s.Description).IsRequired().HasMaxLength(500);

        builder.OwnsOne(s => s.Action, action =>
        {
            action.Property(a => a.ActionType).HasConversion<string>().HasColumnName("ActionType");
            action.Property(a => a.Configuration)
                .HasColumnName("Configuration")
                .HasConversion(
                    v => System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                    v => System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, string>>(v, (System.Text.Json.JsonSerializerOptions?)null) ?? new())
                .Metadata.SetValueComparer(new ValueComparer<Dictionary<string, string>>(
                    (a, b) => ConfigurationsEqual(a, b),
                    d => d.Aggregate(0, (hash, kvp) => HashCode.Combine(hash, kvp.Key.GetHashCode(), kvp.Value.GetHashCode())),
                    d => new Dictionary<string, string>(d)));
        });

        builder.OwnsOne(s => s.Delay, delay =>
        {
            delay.Property(d => d.Value).HasColumnName("DelayDuration");
        });
    }

    private static bool ConfigurationsEqual(Dictionary<string, string>? a, Dictionary<string, string>? b)
    {
        a ??= new();
        b ??= new();
        if (a.Count != b.Count) return false;
        foreach (var kvp in a)
        {
            if (!b.TryGetValue(kvp.Key, out var value) || value != kvp.Value) return false;
        }
        return true;
    }
}
