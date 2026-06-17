using FlowPulse.Application.Common.DTOs;
using MediatR;

namespace FlowPulse.Application.Workflows.Queries.GetExecutionHistory;

public sealed record GetExecutionHistoryQuery(Guid WorkflowId) : IRequest<List<ExecutionDto>>;
