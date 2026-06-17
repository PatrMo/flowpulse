using FlowPulse.Application.Common.DTOs;
using MediatR;

namespace FlowPulse.Application.Workflows.Queries.GetWorkflowById;

public sealed record GetWorkflowByIdQuery(Guid Id) : IRequest<WorkflowDto>;
