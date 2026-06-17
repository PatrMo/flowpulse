using FluentValidation;

namespace FlowPulse.Application.Workflows.Commands.CreateWorkflow;

public sealed class CreateWorkflowValidator : AbstractValidator<CreateWorkflowCommand>
{
    public CreateWorkflowValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(1000);
        RuleFor(x => x.Steps).NotEmpty().WithMessage("Workflow must have at least one step.");
        RuleForEach(x => x.Steps).ChildRules(step =>
        {
            step.RuleFor(s => s.Description).NotEmpty().MaximumLength(500);
            step.RuleFor(s => s.DelayMinutes).GreaterThanOrEqualTo(0);
        });
    }
}
