using FluentValidation;

namespace Application.Users.Queries.GetUsers;

public sealed class GetUsersQueryValidator : AbstractValidator<GetUsersQuery>
{
    public GetUsersQueryValidator()
    {
        RuleFor(x => x.PageNumber).InclusiveBetween(1, 100);
        RuleFor(x => x.PageSize).GreaterThan(0);
    }
}