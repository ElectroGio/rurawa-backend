using FluentValidation;

namespace Application.Roles.Queries.GetRoles;

public sealed class GetRolesQueryValidator : AbstractValidator<GetRolesQuery>
{
    public GetRolesQueryValidator()
    {
        RuleFor(x => x.CompanyId).NotNull();
    }
}