using FlowPulse.Domain.Entities;
using FlowPulse.Domain.Enums;
using FlowPulse.Domain.ValueObjects;
using FluentAssertions;

namespace FlowPulse.Domain.Tests.Entities;

public class WorkflowTests
{
    private static Workflow CreateWorkflow() =>
        new("Test Workflow", "Description", new WorkflowTrigger(TriggerType.Manual));

    private static WorkflowStep BuildStep(Workflow workflow) =>
        new(workflow.Id, 1, "Step 1", new StepAction(ActionType.Log));

    [Fact]
    public void AddStep_IncreasesStepCount()
    {
        var workflow = CreateWorkflow();
        workflow.AddStep("Log step", new StepAction(ActionType.Log));
        workflow.Steps.Should().HaveCount(1);
    }

    [Fact]
    public void Activate_WithSteps_SetsStatusToActive()
    {
        var workflow = CreateWorkflow();
        workflow.AddStep("Log step", new StepAction(ActionType.Log));
        workflow.Activate();
        workflow.Status.Should().Be(WorkflowStatus.Active);
    }

    [Fact]
    public void Activate_WithNoSteps_Throws()
    {
        var workflow = CreateWorkflow();
        var act = () => workflow.Activate();
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Trigger_OnActiveWorkflow_CreatesExecution()
    {
        var workflow = CreateWorkflow();
        workflow.AddStep("Log step", new StepAction(ActionType.Log));
        workflow.Activate();

        var execution = workflow.Trigger("user-1");

        execution.Should().NotBeNull();
        execution.WorkflowId.Should().Be(workflow.Id);
        execution.TriggeredBy.Should().Be("user-1");
    }

    [Fact]
    public void Trigger_OnInactiveWorkflow_Throws()
    {
        var workflow = CreateWorkflow();
        var act = () => workflow.Trigger("user-1");
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Trigger_RaisesDomainEvent()
    {
        var workflow = CreateWorkflow();
        workflow.AddStep("Log step", new StepAction(ActionType.Log));
        workflow.Activate();
        workflow.Trigger("user-1");
        workflow.DomainEvents.Should().HaveCount(1);
    }

    [Fact]
    public void Deactivate_SetsStatusToInactive()
    {
        var workflow = CreateWorkflow();
        workflow.AddStep("Log step", new StepAction(ActionType.Log));
        workflow.Activate();
        workflow.Deactivate();
        workflow.Status.Should().Be(WorkflowStatus.Inactive);
    }
}
