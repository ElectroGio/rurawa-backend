using FluentValidation;

namespace Application.Companies.Commands.UpdateCompany;

public class UpdateCompanyCommandValidator : AbstractValidator<UpdateCompanyCommand>
{
    public UpdateCompanyCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name cannot be empty.")
            .Length(1, 255).WithMessage("Name must be between 3 and 100 characters.")
            .When(x => x.Name != null);

        RuleFor(x => x.TaxId)
            .NotEmpty().WithMessage("Description cannot be empty if provided.")
            .Length(1, 15)
            .When(x => x.TaxId != null);

        RuleFor(x => x.BusinessCategory)
            .NotEmpty().WithMessage("BusinessCategory cannot be empty.")
            .When(x => x.BusinessCategory != null);

        RuleFor(x => x.BusinessSector)
            .NotEmpty().WithMessage("BusinessSector cannot be empty.")
            .When(x => x.BusinessSector != null);

        RuleFor(x => x.EmployeeSize)
            .NotEmpty().WithMessage("EmployeeSize cannot be empty.")
            .When(x => x.EmployeeSize != null);

        // TODO: Search another way to allow update a document without sent all Address properties.
        When(x => x.Address != null, () =>
        {
            
            RuleFor(x => x.Address.Street)
                .NotEmpty().WithMessage("Street cannot be empty if provided.")
                .Length(1, 255).WithMessage("Street must be between 1 and 255 characters.")
                .When(x => x.Address.Street != null);
            
            RuleFor(x => x.Address.City)
                .NotEmpty().WithMessage("City cannot be empty if provided.")
                .MaximumLength(80).WithMessage("City must be up to 80 characters.")
                .When(x => x.Address.City != null);
            
            RuleFor(x => x.Address.State)
                .NotEmpty().WithMessage("State cannot be empty if provided.")
                .MaximumLength(80).WithMessage("State must be up to 80 characters.")
                .When(x => x.Address.State != null);
            
            RuleFor(x => x.Address.Country)
                .NotEmpty().WithMessage("Country cannot be empty if provided.")
                .MaximumLength(80).WithMessage("Country must be up to 80 characters.")
                .When(x => x.Address.Country != null);
        });
        
        RuleFor(company => company.ReasonForUse)
            .NotEmpty().WithMessage("ReasonForUse cannot be empty if provided.")
            .MaximumLength(50).WithMessage("ReasonForUse cannot exceed 50 characters.")
            .When(x => x.ReasonForUse != null);

        RuleFor(company => company.ProfileDescription)
            .NotEmpty().WithMessage("ProfileDescription cannot be empty if provided.")
            .MaximumLength(50).WithMessage("ProfileDescription cannot exceed 50 characters.")
            .When(x => x.ProfileDescription != null);

        RuleFor(company => company.PersonType)
            .NotEmpty().WithMessage("PersonType cannot be empty.")
            .When(x => x.PersonType != null);

        RuleForEach(x => x.MainCrops)
            .NotNull().WithMessage("Crop item cannot be null.")
            .NotEmpty().WithMessage("Crop names cannot be empty.")
            .When(x => x.MainCrops != null);
    }
}