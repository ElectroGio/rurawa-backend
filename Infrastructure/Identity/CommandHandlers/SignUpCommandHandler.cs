using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Authentication.Commands.SignUp;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Entities.JsonModels;
using Domain.ValueObjects;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Identity.CommandHandlers;

public class SignUpCommandHandler : ICommandHandler<SignUpCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICompanyRepository _companyRepository;
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly ISmsVerificationService _smsVerificationService;

    public SignUpCommandHandler(
        IUnitOfWork unitOfWork,
        ICompanyRepository companyRepository,
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        ISmsVerificationService smsVerificationService)
    {
        _unitOfWork = unitOfWork;
        _companyRepository = companyRepository;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _userManager = userManager;
        _roleManager = roleManager;
        _smsVerificationService = smsVerificationService;
    }

    public async Task<Guid> Handle(SignUpCommand request, CancellationToken cancellationToken)
    {
        // Validate if user email already exists
        var existingIdentityUser = await _userManager.FindByEmailAsync(request.User.Email);
        if (existingIdentityUser != null)
        {
            throw new InvalidOperationException($"El correo electrónico {request.User.Email} ya está registrado.");
        }

        // Check if company exists by TaxId
        var companies = await _companyRepository.GetAsync(
            c => c.TaxId == request.Company.TaxId
        );
        var existingCompany = companies.FirstOrDefault();

        Company company;
        if (existingCompany != null)
        {
            // Use existing company
            company = existingCompany;
        }
        else
        {
            // Create new company
            var address = new Address(
                request.Company.Address.Street,
                request.Company.Address.City,
                request.Company.Address.State,
                request.Company.Address.Country
            );

            company = new Company(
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
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Create default roles for the new company
            await CreateDefaultRolesForCompanyAsync(company.Id, cancellationToken);
        }

        // Create domain user
        var user = new User(
            request.User.FirstName,
            request.User.LastName,
            request.User.DocumentNumber,
            request.User.CountryCode,
            request.User.PhoneNumber,
            company.Id
        );

        await _userRepository.AddAsync(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Create identity user
        var phoneNumber = $"+{request.User.CountryCode}{request.User.PhoneNumber}";
        var identityUser = new ApplicationUser
        {
            UserName = request.User.Email,
            Email = request.User.Email,
            PhoneNumber = phoneNumber,
            DomainUserId = user.Id,
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(identityUser, request.User.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException($"Error al crear usuario: {errors}");
        }

        // Ensure "User" role exists in Identity
        if (!await _roleManager.RoleExistsAsync("User"))
        {
            await _roleManager.CreateAsync(new ApplicationRole { Name = "User" });
        }

        // Add default role
        await _userManager.AddToRoleAsync(identityUser, "User");

        // Send phone verification code
        var verificationCode = await _smsVerificationService.SendVerificationCodeAsync(
            phoneNumber,
            cancellationToken
        );

        // Store verification code
        identityUser.PhoneVerificationCode = verificationCode;
        identityUser.PhoneVerificationCodeExpiry = DateTime.UtcNow.AddMinutes(10);
        await _userManager.UpdateAsync(identityUser);

        return user.Id;
    }

    private async Task CreateDefaultRolesForCompanyAsync(Guid companyId, CancellationToken cancellationToken)
    {
        // Define default roles with their permissions
        var defaultRoles = new[]
        {
            new
            {
                Name = "Admin",
                Permissions = new Permissions(
                    canAccessAdminPanel: true,
                    canManageUsers: true
                )
            },
            new
            {
                Name = "User",
                Permissions = new Permissions(
                    canAccessAdminPanel: false,
                    canManageUsers: false
                )
            },
            new
            {
                Name = "Manager",
                Permissions = new Permissions(
                    canAccessAdminPanel: true,
                    canManageUsers: false
                )
            }
        };

        foreach (var roleData in defaultRoles)
        {
            var domainRole = new Role(roleData.Name, companyId, roleData.Permissions);
            await _roleRepository.AddAsync(domainRole);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
