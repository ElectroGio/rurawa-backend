using FluentValidation;

namespace Application.Companies.Commands.CreateCompany;

public sealed class CreateRoleCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(1, 255);
        RuleFor(x => x.TaxId).NotEmpty().Length(1, 15);
        RuleFor(x => x.BusinessCategory).NotEmpty();
        RuleFor(x => x.BusinessSector).NotEmpty();
        RuleFor(x => x.EmployeeSize).NotEmpty();
        RuleFor(x => x.Address).NotNull();
    }
}