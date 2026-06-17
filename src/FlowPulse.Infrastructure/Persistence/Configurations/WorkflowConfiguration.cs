using FlowPulse.Domain.Entities;
using FlowPulse.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlowPulse.Infrastructure.Persistence.Configurations;

public class WorkflowConfiguration : IEntityTypeConfiguration<Workflow>
{
    public void Configure(EntityTypeBuilder<Workflow> builder)
    {
        builder.HasKey(w => w.Id);
        builder.Property(w => w.Name).IsRequired().HasMaxLength(200);
        builder.Property(w => w.Description).HasMaxLength(1000);
        builder.Property(w => w.Status).HasConversion<string>();

        builder.OwnsOne(w => w.WorkflowTrigger, trigger =>
        {
            trigger.Property(t => t.TriggerType).HasConversion<string>().HasColumnName("TriggerType");
            trigger.Property(t => t.EventName).HasColumnName("EventName").HasMaxLength(200);
            trigger.Property(t => t.CronExpression).HasColumnName("CronExpression").HasMaxLength(100);
        });

        builder.HasMany(w => w.Steps)
            .WithOne()
            .HasForeignKey(s => s.WorkflowId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
