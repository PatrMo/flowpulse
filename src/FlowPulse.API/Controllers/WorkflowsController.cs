using FlowPulse.Application.Workflows.Commands.CreateWorkflow;
using FlowPulse.Application.Workflows.Commands.DeleteWorkflow;
using FlowPulse.Application.Workflows.Commands.TriggerWorkflow;
using FlowPulse.Application.Workflows.Commands.UpdateWorkflow;
using FlowPulse.Application.Workflows.Queries.GetAllWorkflows;
using FlowPulse.Application.Workflows.Queries.GetWorkflowById;
using FlowPulse.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlowPulse.API.Controllers;

[ApiController]
[Route("api/workflows")]
public sealed class WorkflowsController : ControllerBase
{
    private readonly IMediator _mediator;

    public WorkflowsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetAllWorkflowsQuery(page, pageSize), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetWorkflowByIdQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkflowRequest request, CancellationToken cancellationToken)
    {
        var command = new CreateWorkflowCommand(
            request.Name,
            request.Description,
            request.TriggerType,
            request.EventName,
            request.CronExpression,
            request.Steps.Select(s => new CreateWorkflowStepDto(s.Order, s.Description, s.ActionType, s.Configuration, s.DelayMinutes)).ToList()
        );
        var id = await _mediator.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateWorkflowRequest request, CancellationToken cancellationToken)
    {
        await _mediator.Send(new UpdateWorkflowCommand(id, request.Name, request.Description, request.TriggerType, request.EventName, request.CronExpression), cancellationToken);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteWorkflowCommand(id), cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:guid}/trigger")]
    public async Task<IActionResult> Trigger(Guid id, [FromBody] TriggerWorkflowRequest request, CancellationToken cancellationToken)
    {
        var executionId = await _mediator.Send(new TriggerWorkflowCommand(id, request.TriggeredBy), cancellationToken);
        return Ok(new { executionId });
    }
}

public sealed record CreateWorkflowRequest(
    string Name,
    string Description,
    TriggerType TriggerType,
    string? EventName,
    string? CronExpression,
    List<CreateWorkflowStepRequest> Steps
);

public sealed record CreateWorkflowStepRequest(
    int Order,
    string Description,
    ActionType ActionType,
    Dictionary<string, string> Configuration,
    int DelayMinutes
);

public sealed record UpdateWorkflowRequest(
    string Name,
    string Description,
    TriggerType TriggerType,
    string? EventName,
    string? CronExpression
);

public sealed record TriggerWorkflowRequest(string TriggeredBy);
