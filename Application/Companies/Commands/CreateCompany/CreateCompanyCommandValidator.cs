using FluentValidation;

namespace Application.Companies.Commands.CreateCompany;

public sealed class CreateCompanyCommandValidator : AbstractValidator<CreateCompanyCommand>
{
    public CreateCompanyCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().Length(1, 255);
        RuleFor(x => x.TaxId).NotEmpty().Length(1, 15);
        RuleFor(x => x.BusinessCategory).NotEmpty();
        RuleFor(x => x.BusinessSector).NotEmpty();
        RuleFor(x => x.EmployeeSize).NotEmpty();
        RuleFor(x => x.Address).NotNull().ChildRules(address =>
        {
            address.RuleFor(x => x.Street).NotEmpty().Length(1, 255).WithMessage("The Street field is required.");
            address.RuleFor(a => a.City).MaximumLength(80).NotEmpty().WithMessage("The City field is required.");
            address.RuleFor(a => a.State).MaximumLength(80).NotEmpty().WithMessage("The State field is required.");
            address.RuleFor(a => a.Country).MaximumLength(80).NotEmpty().WithMessage("The Country field is required.");
        });
        RuleFor(company => company.ReasonForUse).MaximumLength(50).NotEmpty();
        RuleFor(company => company.ProfileDescription).MaximumLength(50).NotEmpty();
        RuleFor(company => company.PersonType).NotEmpty();
        RuleForEach(x => x.MainCrops)
            .NotEmpty().WithMessage("Crop names cannot be empty.").NotNull()
            .When(x => x.MainCrops != null);
    }
}