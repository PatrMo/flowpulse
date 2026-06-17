using FlowPulse.Application.Common.Exceptions;
using FlowPulse.Application.Workflows.Commands.TriggerWorkflow;
using FlowPulse.Domain.Entities;
using FlowPulse.Domain.Enums;
using FlowPulse.Domain.Interfaces;
using FlowPulse.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace FlowPulse.Application.Tests.Workflows;

public class TriggerWorkflowHandlerTests
{
    private readonly Mock<IWorkflowRepository> _workflowRepo = new();
    private readonly Mock<IWorkflowExecutionRepository> _executionRepo = new();
    private readonly TriggerWorkflowHandler _handler;

    public TriggerWorkflowHandlerTests()
    {
        _handler = new TriggerWorkflowHandler(_workflowRepo.Object, _executionRepo.Object);
    }

    [Fact]
    public async Task Handle_ActiveWorkflow_ReturnsExecutionId()
    {
        var workflow = new Workflow("Test", "Desc", new WorkflowTrigger(TriggerType.Manual));
        workflow.AddStep("Step", new StepAction(ActionType.Log));
        workflow.Activate();

        _workflowRepo.Setup(r => r.GetByIdAsync(workflow.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(workflow);

        var command = new TriggerWorkflowCommand(workflow.Id, "user-1");
        var executionId = await _handler.Handle(command, CancellationToken.None);

        executionId.Should().NotBeEmpty();
        _executionRepo.Verify(r => r.AddAsync(It.IsAny<WorkflowExecution>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WorkflowNotFound_ThrowsNotFoundException()
    {
        _workflowRepo.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Workflow?)null);

        var command = new TriggerWorkflowCommand(Guid.NewGuid(), "user-1");
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task Handle_InactiveWorkflow_ThrowsInvalidOperationException()
    {
        var workflow = new Workflow("Test", "Desc", new WorkflowTrigger(TriggerType.Manual));

        _workflowRepo.Setup(r => r.GetByIdAsync(workflow.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(workflow);

        var command = new TriggerWorkflowCommand(workflow.Id, "user-1");
        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
