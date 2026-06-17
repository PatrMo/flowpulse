using FlowPulse.Application.Common.Exceptions;
using FlowPulse.Domain.Interfaces;
using MediatR;

namespace FlowPulse.Application.Workflows.Commands.TriggerWorkflow;

public sealed class TriggerWorkflowHandler : IRequestHandler<TriggerWorkflowCommand, Guid>
{
    private readonly IWorkflowRepository _workflows;
    private readonly IWorkflowExecutionRepository _executions;

    public TriggerWorkflowHandler(IWorkflowRepository workflows, IWorkflowExecutionRepository executions)
    {
        _workflows = workflows;
        _executions = executions;
    }

    public async Task<Guid> Handle(TriggerWorkflowCommand request, CancellationToken cancellationToken)
    {
        var workflow = await _workflows.GetByIdAsync(request.WorkflowId, cancellationToken)
            ?? throw new NotFoundException("Workflow", request.WorkflowId);

        var execution = workflow.Trigger(request.TriggeredBy);
        await _executions.AddAsync(execution, cancellationToken);
        return execution.Id;
    }
}
