using FluentValidation;

namespace Application.Projects.Commands.CreateProject;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    public CreateProjectCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(3, 100);
        RuleFor(x => x.Description).NotEmpty().Length(3, 300);
        // TODO: Establish a pattern for this field.
        RuleFor(x => x.Location).NotEmpty().Length(3, 300);
        RuleFor(x => x.StartDate).NotEmpty().LessThan(x=>x.EndDate);
        RuleFor(x => x.EndDate).NotEmpty().GreaterThan(x => x.StartDate)
            .WithMessage("EndDate must be after StartDate.");
        RuleFor(x => x.ManagerId)
            .NotEmpty().WithMessage("ManagerId is required.");
        // TODO: Ask if ImageUrl field is created in DB.
        RuleFor(x => x.ImageUrl).NotEmpty().Length(3, 300);
        // TODO: Ask if State field is created in DB.
        RuleFor(x => x.State)
            .NotEmpty().WithMessage("State is required.");
    }
}