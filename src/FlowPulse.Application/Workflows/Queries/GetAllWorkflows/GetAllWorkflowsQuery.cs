using FlowPulse.Application.Common.DTOs;
using MediatR;

namespace FlowPulse.Application.Workflows.Queries.GetAllWorkflows;

public sealed record GetAllWorkflowsQuery(int PageNumber = 1, int PageSize = 10) : IRequest<GetAllWorkflowsResult>;

public sealed record GetAllWorkflowsResult(List<WorkflowSummaryDto> Items, int TotalCount, int PageNumber, int PageSize);
