using FluentValidation;

namespace Application.Projects.Queries.GetProjects;

public class GetProjectsQueryValidator:AbstractValidator<GetProjectsQuery>
{
    public GetProjectsQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1).WithMessage("PageNumber must be 1 or greater.");;
        RuleFor(x=>x.PageSize).GreaterThanOrEqualTo(1).WithMessage("PageSize must be 1 or greater.");;
    }
}