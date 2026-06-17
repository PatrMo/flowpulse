using FlowPulse.Domain.Entities;
using FlowPulse.Domain.Interfaces;
using FlowPulse.Domain.ValueObjects;
using MediatR;

namespace FlowPulse.Application.Workflows.Commands.CreateWorkflow;

public sealed class CreateWorkflowHandler : IRequestHandler<CreateWorkflowCommand, Guid>
{
    private readonly IWorkflowRepository _workflows;

    public CreateWorkflowHandler(IWorkflowRepository workflows)
    {
        _workflows = workflows;
    }

    public async Task<Guid> Handle(CreateWorkflowCommand request, CancellationToken cancellationToken)
    {
        var trigger = new WorkflowTrigger(request.TriggerType, request.EventName, request.CronExpression);
        var workflow = new Workflow(request.Name, request.Description, trigger);

        foreach (var step in request.Steps.OrderBy(s => s.Order))
        {
            var action = new StepAction(step.ActionType, step.Configuration);
            var delay = step.DelayMinutes > 0
                ? DelayDuration.FromMinutes(step.DelayMinutes)
                : DelayDuration.None();
            workflow.AddStep(step.Description, action, delay);
        }

        await _workflows.AddAsync(workflow, cancellationToken);
        return workflow.Id;
    }
}
