using Application.Companies.DTOs;
using Application.Users.DTOs;

namespace Application.Authentication.DTOs;

public sealed record SignUpRequest(
    CompanyRequest Company,
    UserRequest User
);