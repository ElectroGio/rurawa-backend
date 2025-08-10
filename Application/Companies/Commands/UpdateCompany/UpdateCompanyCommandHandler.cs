using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Exceptions;
using Domain.ValueObjects;

namespace Application.Companies.Commands.UpdateCompany;

internal sealed class UpdateCompanyCommandHandler: ICommandHandler<UpdateCompanyCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICompanyRepository _companyRepository;

    public UpdateCompanyCommandHandler(IUnitOfWork unitOfWork, ICompanyRepository companyRepository)
    {
        _unitOfWork = unitOfWork;
        _companyRepository = companyRepository;
    }

    public async Task<Guid> Handle(UpdateCompanyCommand request, CancellationToken cancellationToken)
    {
        // 1. Try to find a project with the id sent.
        var company = await _companyRepository.GetByIdAsync(request.Id);

        if (company is null) throw new CompanyNotFoundException(request.Id);

        // 2. Update each property sent into request.
        if (request.Name is not null)
            company.UpdateName(request.Name);
        
        if (request.TaxId is not null)
            company.UpdateTaxId(request.TaxId);

        if (request.BusinessCategory is not null)
            company.UpdateBusinessCategory(request.BusinessCategory);
        
        if (request.BusinessSector is not null)
            company.UpdateBusinessSector(request.BusinessSector); 
        
        if (request.EmployeeSize is not null)
            company.UpdateEmployeeSize(request.EmployeeSize); 
        
        if (request.Address is not null)
            company.UpdateAddress(request.Address);
        
        if (request.ReasonForUse is not null)
            company.UpdateReasonForUse(request.ReasonForUse);
        
        if (request.ProfileDescription is not null)
            company.UpdateProfileDescription(request.ProfileDescription);
        
        if (request.PersonType is not null)
            company.UpdatePersonType(request.PersonType);
        
        if (request.MainCrops is not null)
            company.UpdateMainCrops(request.MainCrops);
        
        // 4. Adds the project to the repository using the provided abstraction.
        await _companyRepository.UpdateAsync(company);
        // 5. Commits the changes to the database.
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return company.Id;
    }
}