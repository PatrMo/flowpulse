using FlowPulse.Application.Common.Exceptions;
using FlowPulse.Domain.Interfaces;
using MediatR;

namespace FlowPulse.Application.Workflows.Commands.DeleteWorkflow;

public sealed class DeleteWorkflowHandler : IRequestHandler<DeleteWorkflowCommand>
{
    private readonly IWorkflowRepository _workflows;

    public DeleteWorkflowHandler(IWorkflowRepository workflows)
    {
        _workflows = workflows;
    }

    public async Task Handle(DeleteWorkflowCommand request, CancellationToken cancellationToken)
    {
        var workflow = await _workflows.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Workflow", request.Id);

        await _workflows.DeleteAsync(workflow, cancellationToken);
    }
}
