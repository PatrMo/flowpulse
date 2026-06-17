using FlowPulse.Application.Common.DTOs;
using FlowPulse.Application.Common.Exceptions;
using FlowPulse.Application.Common.Mappings;
using FlowPulse.Domain.Interfaces;
using MediatR;

namespace FlowPulse.Application.Workflows.Queries.GetWorkflowById;

public sealed class GetWorkflowByIdHandler : IRequestHandler<GetWorkflowByIdQuery, WorkflowDto>
{
    private readonly IWorkflowRepository _workflows;

    public GetWorkflowByIdHandler(IWorkflowRepository workflows)
    {
        _workflows = workflows;
    }

    public async Task<WorkflowDto> Handle(GetWorkflowByIdQuery request, CancellationToken cancellationToken)
    {
        var workflow = await _workflows.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException("Workflow", request.Id);

        return workflow.ToDto();
    }
}
