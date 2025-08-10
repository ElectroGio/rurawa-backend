using Application.Abstractions.Messaging;
using Application.Abstractions.Services;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;
using Domain.Exceptions;

namespace Application.Users.Commands.UpdateUser;

internal sealed class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;
    private readonly IRoleRepository _roleRepository;

    public UpdateUserCommandHandler(IUnitOfWork unitOfWork,
        IUserRepository userRepository, IRoleRepository roleRepository)
    {
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
        _roleRepository = roleRepository;
    }

    public async Task<Guid> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user is null) throw new UserNotFoundException(request.Id);

        Console.WriteLine("-----------------------------------------------------");
        Console.WriteLine(user);
        Console.WriteLine("-----------------------------------------------------");
        Console.WriteLine(request.BloodType);
        Console.WriteLine(request.FirstName);
        Console.WriteLine("--------------|||||||||||||||||||||------------------------");

        if (request.FirstName is not null)
            user.UpdateFirstName(request.FirstName);

        if (request.LastName is not null)
            user.UpdateLastName(request.LastName);

        if (request.CountryCode is not null && request.PhoneNumber is not null)
            user.UpdatePhoneNumber(request.CountryCode, request.PhoneNumber);

        if (request.Emails is not null)
        {
            var requestEmails = request.Emails.Select(email => email.EmailAddress).ToHashSet();
            var emailsToRemove = user.Emails.Where(email => !requestEmails.Contains(email.EmailAddress)).ToList();
            foreach (var email in emailsToRemove)
            {
                user.RemoveEmail(email);
            }

            var currentEmails = user.Emails.Select(email => email.EmailAddress).ToHashSet();
            var emailsToAdd = request.Emails.Where(emailDto => !currentEmails.Contains(emailDto.EmailAddress)).ToList();
            foreach (var emailDto in emailsToAdd)
            {
                var email = new Email(emailDto.EmailAddress, user.Id, isPrimary: emailDto.IsPrimary);
                user.AddEmail(email);
            }
        }

        if (request.Roles is not null)
        {
            var requestRoleIds = request.Roles.ToHashSet();
            var rolesToRemove = user.Roles.Where(role => !requestRoleIds.Contains(role.Id)).ToList();
            foreach (var role in rolesToRemove)
            {
                user.RemoveRole(role);
            }

            var currentRoleIds = user.Roles.Select(role => role.Id).ToHashSet();
            var rolesToAdd = request.Roles.Where(roleId => !currentRoleIds.Contains(roleId)).ToList();
            foreach (var roleId in rolesToAdd)
            {
                var roleToAdd = await _roleRepository.GetByIdAsync(roleId);
                if (roleToAdd is null) throw new RoleNotFoundException(roleId);
                user.AddRole(roleToAdd);
            }
        }
        
        if (request.Profession is not null)
            user.UpdateProfession(request.Profession);

        if (request.State is not null)
            user.UpdateState(request.State);

        if (request.City is not null)
            user.UpdateCity(request.City);

        if (request.DateOfBirth.HasValue)
            user.UpdateDateOfBirth(request.DateOfBirth.Value);

        if (request.BloodType is not null)
            user.UpdateBloodType(request.BloodType);

        await _userRepository.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return user.Id;
    }
}