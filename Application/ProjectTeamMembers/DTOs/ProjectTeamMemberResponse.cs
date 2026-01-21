namespace Application.ProjectTeamMembers.DTOs;

public sealed record ProjectTeamMemberResponse(
    Guid Id,
    Guid ProjectId,
    Guid UserId,
    string Role,
    UserInfo? User
);

public sealed record UserInfo(
    Guid Id,
    string FirstName,
    string LastName,
    string Email,
    string? ProfileImage
);
