using FlowPulse.Application.Common.DTOs;
using FlowPulse.Domain.Entities;

namespace FlowPulse.Application.Common.Mappings;

public static class MappingProfile
{
    public static WorkflowDto ToDto(this Workflow workflow) => new()
    {
        Id = workflow.Id,
        Name = workflow.Name,
        Description = workflow.Description,
        Status = workflow.Status,
        TriggerType = workflow.WorkflowTrigger.TriggerType,
        EventName = workflow.WorkflowTrigger.EventName,
        CronExpression = workflow.WorkflowTrigger.CronExpression,
        CreatedAt = workflow.CreatedAt,
        UpdatedAt = workflow.UpdatedAt,
        Steps = workflow.Steps.Select(s => s.ToDto()).ToList()
    };

    public static WorkflowSummaryDto ToSummaryDto(this Workflow workflow) => new()
    {
        Id = workflow.Id,
        Name = workflow.Name,
        Description = workflow.Description,
        Status = workflow.Status,
        TriggerType = workflow.WorkflowTrigger.TriggerType,
        StepCount = workflow.Steps.Count,
        CreatedAt = workflow.CreatedAt
    };

    public static WorkflowStepDto ToDto(this WorkflowStep step) => new()
    {
        Id = step.Id,
        Order = step.Order,
        Description = step.Description,
        ActionType = step.Action.ActionType,
        Configuration = step.Action.Configuration,
        DelayMinutes = step.Delay.Value.TotalMinutes
    };

    public static ExecutionDto ToDto(this WorkflowExecution execution) => new()
    {
        Id = execution.Id,
        WorkflowId = execution.WorkflowId,
        TriggeredBy = execution.TriggeredBy,
        Status = execution.Status,
        StartedAt = execution.StartedAt,
        CompletedAt = execution.CompletedAt,
        CurrentStepIndex = execution.CurrentStepIndex,
        ErrorMessage = execution.ErrorMessage,
        RetryCount = execution.RetryCount
    };

    public static NotificationDto ToDto(this Notification notification) => new()
    {
        Id = notification.Id,
        UserId = notification.UserId,
        Title = notification.Title,
        Message = notification.Message,
        IsRead = notification.IsRead,
        CreatedAt = notification.CreatedAt,
        WorkflowExecutionId = notification.WorkflowExecutionId
    };
}
