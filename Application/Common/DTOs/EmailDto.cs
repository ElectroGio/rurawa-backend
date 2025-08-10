namespace Application.Common.DTOs;

public sealed record EmailDto(
    string EmailAddress,
    bool IsPrimary
);