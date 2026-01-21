using FluentValidation;

namespace Application.Authentication.Commands.Login;

public class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email es requerido")
            .EmailAddress().WithMessage("Email no es válido");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password es requerido");
    }
}
