using FlowPulse.Application.Common.Exceptions;
using FlowPulse.Domain.Interfaces;
using FlowPulse.Domain.ValueObjects;
using MediatR;

namespace FlowPulse.Application.Workflows.Commands.UpdateWorkflow;

public sealed class UpdateWorkflowHandler : IRequestHandler<UpdateWorkflowCommand>
{
    private readonly IWorkflowRepository _workflows;

    public UpdateWorkflowHandler(IWorkflowRepository workflows)
    {
        _workflows = workflows;
    }

    public async Task Handle(UpdateWorkflowCommand request, CancellationToken cancellationToken)
    {
        var workflow = await _workflows.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Workflow", request.Id);

        var trigger = new WorkflowTrigger(request.TriggerType, request.EventName, request.CronExpression);
        workflow.Update(request.Name, request.Description, trigger);
        await _workflows.UpdateAsync(workflow, cancellationToken);
    }
}
