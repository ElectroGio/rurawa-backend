using FluentValidation;

namespace Application.Activities.Commands.UpdateActivity;

public class UpdateActivityCommandValidator:AbstractValidator<UpdateActivityCommand>
{
    public UpdateActivityCommandValidator()
    {
        RuleFor(x => x.Name).Length(3, 100);
        RuleFor(x => x.Description).Length(3, 100);
        RuleFor(x => x.StartDate)
            .LessThan(x=>x.EndDate)
            .WithMessage("startDate must be less than endDate.");
        RuleFor(x => x.EndDate)
            .GreaterThan(x => x.StartDate)
            .WithMessage("endDate must be after startDate.");
        // RuleFor(x => x.Type)
        //     .Must(type => type == "Survey" || type == "Training")
        //     .WithMessage("Type must be either 'Survey' or 'Training'.");
    }
}