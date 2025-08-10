using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.Companies.Commands.CreateCompany;

internal sealed class CreateCompanyCommandHandler : ICommandHandler<CreateCompanyCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICompanyRepository _companyRepository;

    public CreateCompanyCommandHandler(IUnitOfWork unitOfWork, ICompanyRepository companyRepository)
    {
        _unitOfWork = unitOfWork;
        _companyRepository = companyRepository;
    }

    public async Task<Guid> Handle(CreateCompanyCommand request, CancellationToken cancellationToken)
    {
        var company = new Company(
            request.Name,
            request.TaxId,
            request.BusinessCategory,
            request.BusinessSector,
            request.EmployeeSize,
            request.Address,
            request.ReasonForUse,
            request.ProfileDescription,
            request.PersonType,
            request.MainCrops
        );
            
        await _companyRepository.AddAsync(company);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        
        return company.Id;
    }
}