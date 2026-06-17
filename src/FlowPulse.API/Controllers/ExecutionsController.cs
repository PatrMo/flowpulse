using FlowPulse.Application.Workflows.Queries.GetExecutionHistory;
using FlowPulse.Domain.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FlowPulse.API.Controllers;

[ApiController]
[Route("api/executions")]
public sealed class ExecutionsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly IWorkflowExecutionRepository _executions;

    public ExecutionsController(IMediator mediator, IWorkflowExecutionRepository executions)
    {
        _mediator = mediator;
        _executions = executions;
    }

    [HttpGet]
    public async Task<IActionResult> GetByWorkflow([FromQuery] Guid workflowId, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetExecutionHistoryQuery(workflowId), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var execution = await _executions.GetByIdAsync(id, cancellationToken);
        if (execution is null) return NotFound();
        return Ok(execution);
    }
}
