using FluentValidation;

namespace Application.Users.Commands.UpdateUser;

public sealed class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().Length(1, 100).When(x => x.FirstName is not null);
        RuleFor(x => x.LastName).NotEmpty().Length(1, 100).When(x => x.LastName is not null);
        RuleFor(x => x.CountryCode).NotEmpty().When(x => x.CountryCode is not null);
        RuleFor(x => x.PhoneNumber).NotEmpty().When(x => x.PhoneNumber is not null);
        RuleFor(x => x.Emails).NotEmpty().ForEach(email =>
        {
            email.NotNull().ChildRules(v => { v.RuleFor(e => e.EmailAddress).NotEmpty().EmailAddress(); });
        }).When(x => x.Emails is not null);
        RuleFor(x => x.Roles).NotEmpty().ForEach(role => { role.NotEmpty(); }).When(x => x.Roles is not null);
    }
}