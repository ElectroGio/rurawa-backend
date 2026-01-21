using FluentValidation;

namespace Application.Authentication.Commands.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email es requerido")
            .EmailAddress().WithMessage("Email no es válido");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password es requerido")
            .MinimumLength(8).WithMessage("Password debe tener al menos 8 caracteres")
            .Matches(@"[A-Z]").WithMessage("Password debe contener al menos una mayúscula")
            .Matches(@"[a-z]").WithMessage("Password debe contener al menos una minúscula")
            .Matches(@"[0-9]").WithMessage("Password debe contener al menos un número")
            .Matches(@"[\W_]").WithMessage("Password debe contener al menos un carácter especial");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("Nombre es requerido")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Apellido es requerido")
            .MaximumLength(100);

        RuleFor(x => x.DocumentNumber)
            .NotEmpty().WithMessage("Número de documento es requerido");

        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Número de teléfono es requerido");

        RuleFor(x => x.CountryCode)
            .NotEmpty().WithMessage("Código de país es requerido");

        RuleFor(x => x.CompanyId)
            .NotEmpty().WithMessage("CompanyId es requerido");
    }
}
