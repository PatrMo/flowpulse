using FlowPulse.Domain.Entities;
using FlowPulse.Domain.Enums;
using FlowPulse.Domain.ValueObjects;
using FluentAssertions;

namespace FlowPulse.Domain.Tests.Entities;

public class WorkflowStepTests
{
    private static Workflow CreateWorkflow() =>
        new("Test Workflow", "Description", new WorkflowTrigger(TriggerType.Manual));

    [Fact]
    public void AddStep_AssignsSequentialOrder()
    {
        var workflow = CreateWorkflow();
        workflow.AddStep("Step 1", new StepAction(ActionType.Log));
        workflow.AddStep("Step 2", new StepAction(ActionType.Wait));

        workflow.Steps[0].Order.Should().Be(1);
        workflow.Steps[1].Order.Should().Be(2);
    }

    [Fact]
    public void AddStep_StoresActionConfig()
    {
        var workflow = CreateWorkflow();
        var action = new StepAction(ActionType.SendWebhook, new Dictionary<string, string> { ["url"] = "https://example.com" });

        workflow.AddStep("Webhook step", action);

        workflow.Steps[0].Action.Configuration.Should().ContainKey("url");
    }

    [Fact]
    public void Constructor_SetsWorkflowId()
    {
        var workflow = CreateWorkflow();
        workflow.AddStep("Step 1", new StepAction(ActionType.Log));

        workflow.Steps[0].WorkflowId.Should().Be(workflow.Id);
    }
}
