using FlowPulse.Domain.Enums;
using FlowPulse.Domain.Events;
using FlowPulse.Domain.ValueObjects;

namespace FlowPulse.Domain.Entities;

public class Workflow : BaseEntity
{
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public WorkflowStatus Status { get; private set; } = WorkflowStatus.Draft;
    public WorkflowTrigger WorkflowTrigger { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private readonly List<WorkflowStep> _steps = [];
    public IReadOnlyList<WorkflowStep> Steps => _steps.AsReadOnly();

    private Workflow() { }

    public Workflow(string name, string description, WorkflowTrigger trigger)
    {
        Name = name;
        Description = description;
        WorkflowTrigger = trigger;
        CreatedAt = DateTime.UtcNow;
    }

    public void AddStep(string description, StepAction action, DelayDuration? delay = null)
    {
        var step = new WorkflowStep(Id, _steps.Count + 1, description, action, delay);
        _steps.Add(step);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Update(string name, string description, WorkflowTrigger trigger)
    {
        Name = name;
        Description = description;
        WorkflowTrigger = trigger;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Activate()
    {
        if (_steps.Count == 0)
            throw new InvalidOperationException("Cannot activate a workflow with no steps.");
        Status = WorkflowStatus.Active;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        Status = WorkflowStatus.Inactive;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Archive()
    {
        Status = WorkflowStatus.Archived;
        UpdatedAt = DateTime.UtcNow;
    }

    public WorkflowExecution Trigger(string triggeredBy)
    {
        if (Status != WorkflowStatus.Active)
            throw new InvalidOperationException("Cannot trigger an inactive workflow.");

        var execution = new WorkflowExecution(Id, triggeredBy);
        AddDomainEvent(new WorkflowTriggeredEvent(Id, execution.Id, triggeredBy));
        return execution;
    }
}
