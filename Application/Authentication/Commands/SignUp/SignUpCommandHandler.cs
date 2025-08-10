using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Entities.JsonModels;
using Domain.ValueObjects;

namespace Application.Authentication.Commands.SignUp;

internal sealed class SignUpCommandHandler : ICommandHandler<SignUpCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICompanyRepository _companyRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICognitoService _cognitoService;

    public SignUpCommandHandler(IUnitOfWork unitOfWork,
        ICompanyRepository companyRepository, IUserRepository userRepository, ICognitoService cognitoService)
    {
        _unitOfWork = unitOfWork;
        _companyRepository = companyRepository;
        _userRepository = userRepository;
        _cognitoService = cognitoService;
    }

    public async Task<Guid> Handle(SignUpCommand request, CancellationToken cancellationToken)
    {
        await _cognitoService.SignUpAsync(request.User.DocumentNumber, request.User.Password);
        
        var address = new Address(
            request.Company.Address.Street,
            request.Company.Address.City,
            request.Company.Address.State,
            request.Company.Address.Country
        );
        
        var company = new Company(
            request.Company.Name,
            request.Company.TaxId,
            request.Company.BusinessCategory,
            request.Company.BusinessSector,
            request.Company.EmployeeSize,
            address,
            request.Company.ReasonForUse,
            request.Company.ProfileDescription,
            request.Company.PersonType,
            request.Company.MainCrops
        );
        
        await _companyRepository.AddAsync(company);

        var user = new User(
            request.User.FirstName,
            request.User.LastName,
            request.User.DocumentNumber,
            request.User.CountryCode,
            request.User.PhoneNumber,
            company.Id
        );
        
        var email = new Email(request.User.Email, user.Id, isPrimary: true, isVerified: false);
        user.AddEmail(email);
        
        var role = new Role("Owner", company.Id, Permissions.FullAccess());
        user.AddRole(role);
        
        await _userRepository.AddAsync(user);
        
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        
        return user.Id;
    }
}