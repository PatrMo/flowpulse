using FlowPulse.Application.Workflows.Queries.GetAllWorkflows;
using FlowPulse.Domain.Entities;
using FlowPulse.Domain.Enums;
using FlowPulse.Domain.Interfaces;
using FlowPulse.Domain.ValueObjects;
using FluentAssertions;
using Moq;

namespace FlowPulse.Application.Tests.Workflows;

public class GetAllWorkflowsHandlerTests
{
    private readonly Mock<IWorkflowRepository> _repoMock = new();
    private readonly GetAllWorkflowsHandler _handler;

    public GetAllWorkflowsHandlerTests()
    {
        _handler = new GetAllWorkflowsHandler(_repoMock.Object);
    }

    private static Workflow CreateWorkflow(string name) =>
        new(name, "Desc", new WorkflowTrigger(TriggerType.Manual));

    [Fact]
    public async Task Handle_ReturnsPaginatedResult()
    {
        var workflows = new List<Workflow> { CreateWorkflow("A"), CreateWorkflow("B") };
        _repoMock.Setup(r => r.GetAllAsync(1, 10, It.IsAny<CancellationToken>())).ReturnsAsync(workflows);
        _repoMock.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(5);

        var result = await _handler.Handle(new GetAllWorkflowsQuery(1, 10), CancellationToken.None);

        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(5);
        result.PageNumber.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    [Fact]
    public async Task Handle_MapsWorkflowsToSummaryDtos()
    {
        var workflow = CreateWorkflow("Mapped Workflow");
        workflow.AddStep("Step 1", new StepAction(ActionType.Log));
        _repoMock.Setup(r => r.GetAllAsync(1, 10, It.IsAny<CancellationToken>())).ReturnsAsync([workflow]);
        _repoMock.Setup(r => r.CountAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _handler.Handle(new GetAllWorkflowsQuery(1, 10), CancellationToken.None);

        var dto = result.Items.Single();
        dto.Name.Should().Be("Mapped Workflow");
        dto.StepCount.Should().Be(1);
    }
}
