
using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Users.Commands.CreateUser;

internal sealed class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;
    private readonly ICompanyRepository _companyRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly ICognitoService _cognitoService;

    public CreateUserCommandHandler(IUnitOfWork unitOfWork,
        IUserRepository userRepository, ICompanyRepository companyRepository, ICognitoService cognitoService, IRoleRepository roleRepository)
    {
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _companyRepository = companyRepository;
        _roleRepository = roleRepository;
        _cognitoService = cognitoService;
    }

    public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var company = await _companyRepository.GetByIdAsync(request.CompanyId);
        if (company is null) throw new CompanyNotFoundException(request.CompanyId);

        var user = new User(
            request.FirstName,
            request.LastName,
            request.DocumentNumber,
            request.CountryCode,
            request.PhoneNumber,
            request.CompanyId
        );

        foreach (var emailDto in request.Emails)
        {
            var email = new Email(emailDto.EmailAddress, user.Id, isPrimary: emailDto.IsPrimary);
            user.AddEmail(email);
        }
        
        foreach (var roleId in request.Roles)
        {
            var role = await _roleRepository.GetByIdAsync(roleId);
            if (role is null) throw new RoleNotFoundException(roleId);
            user.AddRole(role); 
        }
        
        await _cognitoService.SignUpAsync(request.DocumentNumber, request.Password);
        await _userRepository.AddAsync(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        
        return user.Id;
    }
}