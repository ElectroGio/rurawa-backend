using Application.Users.DTOs;

namespace Application.Groups.DTOs;

public sealed record GroupWithUsersResponse(
    Guid Id,
    string Name,
    string? Description,
    Guid CompanyId,
    List<UserResponse> Users,
    DateTime CreatedAt
);
