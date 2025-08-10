using FluentValidation;

namespace Application.Activities.Queries.GetActivities;

public class GetActivitiesQueryValidator:AbstractValidator<GetActivitiesQuery>
{
    public GetActivitiesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1).WithMessage("PageNumber must be 1 or greater.");;
        RuleFor(x=>x.PageSize).GreaterThanOrEqualTo(1).WithMessage("PageSize must be 1 or greater.");;
    }
}