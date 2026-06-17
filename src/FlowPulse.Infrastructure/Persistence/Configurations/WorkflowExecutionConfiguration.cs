using FlowPulse.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FlowPulse.Infrastructure.Persistence.Configurations;

public class WorkflowExecutionConfiguration : IEntityTypeConfiguration<WorkflowExecution>
{
    public void Configure(EntityTypeBuilder<WorkflowExecution> builder)
    {
        builder.HasKey(e => e.Id);
        builder.Property(e => e.TriggeredBy).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Status).HasConversion<string>();
        builder.Property(e => e.ErrorMessage).HasMaxLength(2000);
    }
}
