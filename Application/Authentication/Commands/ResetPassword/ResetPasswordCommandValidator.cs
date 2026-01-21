using FluentValidation;

namespace Application.Authentication.Commands.ResetPassword;

public class ResetPasswordCommandValidator : AbstractValidator<ResetPasswordCommand>
{
    public ResetPasswordCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email es requerido")
            .EmailAddress().WithMessage("Email no es válido");

        RuleFor(x => x.Token)
            .NotEmpty().WithMessage("Token es requerido");

        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("Password es requerido")
            .MinimumLength(8).WithMessage("Password debe tener al menos 8 caracteres")
            .Matches(@"[A-Z]").WithMessage("Password debe contener al menos una mayúscula")
            .Matches(@"[a-z]").WithMessage("Password debe contener al menos una minúscula")
            .Matches(@"[0-9]").WithMessage("Password debe contener al menos un número")
            .Matches(@"[\W_]").WithMessage("Password debe contener al menos un carácter especial");
    }
}
