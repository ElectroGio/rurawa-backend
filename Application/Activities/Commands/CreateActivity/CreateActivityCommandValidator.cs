using FluentValidation;

namespace Application.Activities.Commands.CreateActivity;

public class CreateActivityCommandValidator: AbstractValidator<CreateActivityCommand>
{
    public CreateActivityCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(3, 100);
        RuleFor(x => x.Description).NotEmpty().Length(3, 100);
        RuleFor(x => x.StartDate).NotEmpty()
            .LessThan(x=>x.EndDate)
            .WithMessage("startDate must be less than endDate.");
        RuleFor(x => x.EndDate).NotEmpty()
            .GreaterThan(x => x.StartDate)
            .WithMessage("endDate must be after startDate.");
        RuleFor(x => x.Type)
            .NotEmpty()
            .Must(type => type == "Survey" || type == "Training")
            .WithMessage("Type must be either 'Survey' or 'Training'.");
    }
}