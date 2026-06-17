using FlowPulse.Application.Common.Mappings;
using FlowPulse.Domain.Interfaces;
using MediatR;

namespace FlowPulse.Application.Workflows.Queries.GetAllWorkflows;

public sealed class GetAllWorkflowsHandler : IRequestHandler<GetAllWorkflowsQuery, GetAllWorkflowsResult>
{
    private readonly IWorkflowRepository _workflows;

    public GetAllWorkflowsHandler(IWorkflowRepository workflows)
    {
        _workflows = workflows;
    }

    public async Task<GetAllWorkflowsResult> Handle(GetAllWorkflowsQuery request, CancellationToken cancellationToken)
    {
        var total = await _workflows.CountAsync(cancellationToken);
        var items = await _workflows.GetAllAsync(request.PageNumber, request.PageSize, cancellationToken);
        return new GetAllWorkflowsResult(
            items.Select(w => w.ToSummaryDto()).ToList(),
            total,
            request.PageNumber,
            request.PageSize);
    }
}
