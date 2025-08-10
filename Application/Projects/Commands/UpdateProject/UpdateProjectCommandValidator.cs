using FluentValidation;

namespace Application.Projects.Commands.UpdateProject;

public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectCommandValidator()
    {
        RuleFor(x => x.Name).Length(3, 100);
        RuleFor(x => x.Description).Length(3, 300);
        // TODO: Establish a pattern for this field.
        RuleFor(x => x.Location).Length(3, 300);
        RuleFor(x => x.StartDate)
            .LessThan(x => x.EndDate.Value)
            .WithMessage("startDate must be less than endDate.")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate.Value)
            .WithMessage("endDate must be after startDate.")
            .When(x => x.StartDate.HasValue && x.EndDate.HasValue);
        RuleFor(x => x.ManagerId)
            .NotEmpty().WithMessage("ManagerId is required.");
        RuleFor(x => x.ImageUrl).Length(3, 300);
        // TODO: Ask to about the possibles project states.
        RuleFor(x => x.State).Length(3, 50);
    }
}