using Application.Abstractions.Messaging;
using Application.Companies.DTOs;
using Application.Users.DTOs;

namespace Application.Authentication.Commands.SignUp;

public sealed record SignUpCommand(
    CompanyRequest Company,
    UserRequest User
) : ICommand<Guid>;