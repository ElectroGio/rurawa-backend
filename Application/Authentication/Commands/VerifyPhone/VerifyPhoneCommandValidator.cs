using FluentValidation;

namespace Application.Authentication.Commands.VerifyPhone;

public class VerifyPhoneCommandValidator : AbstractValidator<VerifyPhoneCommand>
{
    public VerifyPhoneCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId es requerido");

        RuleFor(x => x.Code)
            .NotEmpty().WithMessage("Código es requerido")
            .Length(6).WithMessage("Código debe tener 6 dígitos");
    }
}
