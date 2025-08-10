using FluentValidation;

namespace Application.Activities.Queries.GetActivityById;

public class GetActivityByIdQueryValidator:AbstractValidator<GetActivityByIdQuery>
{
    public GetActivityByIdQueryValidator()
    {
        RuleFor(x => x.Id).NotEmpty().WithMessage("The Id must not be empty");
    }
}