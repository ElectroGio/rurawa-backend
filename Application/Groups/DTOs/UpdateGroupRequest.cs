namespace Application.Groups.DTOs;

public sealed record UpdateGroupRequest(
    string? Name,
    string? Description
);
