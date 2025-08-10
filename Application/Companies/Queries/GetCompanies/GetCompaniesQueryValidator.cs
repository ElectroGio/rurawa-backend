using FluentValidation;

namespace Application.Companies.Queries.GetCompanies;

public class GetCompaniesQueryValidator:AbstractValidator<GetCompaniesQuery>
{
    public GetCompaniesQueryValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1).WithMessage("PageNumber must be 1 or greater.");
        RuleFor(x=>x.PageSize).GreaterThanOrEqualTo(1).WithMessage("PageSize must be 1 or greater.");
    }
}