using FluentValidation;

namespace Application.Authentication.Commands.ConfirmForgotPassword;

public sealed class ConfirmForgotPasswordCommandValidator : AbstractValidator<ConfirmForgotPasswordCommand>
{
    public ConfirmForgotPasswordCommandValidator()
    {
        RuleFor(x => x.Username).NotEmpty().Length(1, 128);
        RuleFor(x => x.Password).NotEmpty().Length(1, 256);
        RuleFor(x => x.ConfirmationCode).NotEmpty().Length(1, 2048);
    }
}