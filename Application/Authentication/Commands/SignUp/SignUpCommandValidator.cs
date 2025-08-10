using FluentValidation;

namespace Application.Authentication.Commands.SignUp;

public sealed class SignUpCommandValidator : AbstractValidator<SignUpCommand>
{
    public SignUpCommandValidator()
    {
        RuleFor(x => x.Company.Name).NotEmpty().Length(1, 255);
        RuleFor(x => x.Company.TaxId).NotEmpty().Length(1, 15);
        RuleFor(x => x.Company.BusinessCategory).NotEmpty();
        RuleFor(x => x.Company.BusinessSector).NotEmpty();
        RuleFor(x => x.Company.EmployeeSize).NotEmpty();
        RuleFor(x => x.Company.Address).NotNull();
        
        RuleFor(x => x.User.FirstName).NotEmpty().Length(1, 100);
        RuleFor(x => x.User.LastName).NotEmpty().Length(1, 100);
        RuleFor(x => x.User.DocumentNumber).NotEmpty().Length(1, 20);
        RuleFor(x => x.User.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.User.CountryCode).NotEmpty();
        RuleFor(x => x.User.PhoneNumber).NotEmpty();
        RuleFor(x => x.User.Password).NotEmpty();
    }
}