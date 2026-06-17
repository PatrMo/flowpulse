using FlowPulse.Application.Common.DTOs;
using FlowPulse.Application.Common.Mappings;
using FlowPulse.Domain.Interfaces;
using MediatR;

namespace FlowPulse.Application.Workflows.Queries.GetExecutionHistory;

public sealed class GetExecutionHistoryHandler : IRequestHandler<GetExecutionHistoryQuery, List<ExecutionDto>>
{
    private readonly IWorkflowExecutionRepository _executions;

    public GetExecutionHistoryHandler(IWorkflowExecutionRepository executions)
    {
        _executions = executions;
    }

    public async Task<List<ExecutionDto>> Handle(GetExecutionHistoryQuery request, CancellationToken cancellationToken)
    {
        var executions = await _executions.GetByWorkflowIdAsync(request.WorkflowId, cancellationToken);
        return executions.Select(e => e.ToDto()).ToList();
    }
}
