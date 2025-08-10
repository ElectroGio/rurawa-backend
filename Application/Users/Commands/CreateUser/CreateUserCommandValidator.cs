using FluentValidation;

namespace Application.Users.Commands.CreateUser;

public sealed class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().Length(1, 100);
        RuleFor(x => x.LastName).NotEmpty().Length(1, 100);
        RuleFor(x => x.DocumentNumber).NotEmpty().Length(1, 20);
        RuleFor(x => x.Emails).NotEmpty().ForEach(email =>
        {
            email.NotNull().ChildRules(v =>
            {
                v.RuleFor(e => e.EmailAddress).NotEmpty().EmailAddress();
            });
        });
        RuleFor(x => x.CountryCode).NotEmpty();
        RuleFor(x => x.PhoneNumber).NotEmpty();
    }
}