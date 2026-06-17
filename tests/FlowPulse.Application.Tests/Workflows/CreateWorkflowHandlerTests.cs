using FlowPulse.Application.Workflows.Commands.CreateWorkflow;
using FlowPulse.Domain.Entities;
using FlowPulse.Domain.Enums;
using FlowPulse.Domain.Interfaces;
using FluentAssertions;
using Moq;

namespace FlowPulse.Application.Tests.Workflows;

public class CreateWorkflowHandlerTests
{
    private readonly Mock<IWorkflowRepository> _repoMock = new();
    private readonly CreateWorkflowHandler _handler;

    public CreateWorkflowHandlerTests()
    {
        _handler = new CreateWorkflowHandler(_repoMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_ReturnsNewId()
    {
        var command = new CreateWorkflowCommand(
            "Test",
            "Desc",
            TriggerType.Manual,
            null,
            null,
            [new CreateWorkflowStepDto(1, "Step 1", ActionType.Log, [], 0)]
        );

        var id = await _handler.Handle(command, CancellationToken.None);

        id.Should().NotBeEmpty();
        _repoMock.Verify(r => r.AddAsync(It.IsAny<Workflow>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_MultipleSteps_AddsAllSteps()
    {
        Workflow? captured = null;
        _repoMock
            .Setup(r => r.AddAsync(It.IsAny<Workflow>(), It.IsAny<CancellationToken>()))
            .Callback<Workflow, CancellationToken>((w, _) => captured = w)
            .Returns(Task.CompletedTask);

        var command = new CreateWorkflowCommand(
            "Test",
            "Desc",
            TriggerType.Manual,
            null,
            null,
            [
                new CreateWorkflowStepDto(1, "Step 1", ActionType.Log, [], 0),
                new CreateWorkflowStepDto(2, "Step 2", ActionType.Wait, [], 30)
            ]
        );

        await _handler.Handle(command, CancellationToken.None);

        captured.Should().NotBeNull();
        captured!.Steps.Should().HaveCount(2);
    }
}
