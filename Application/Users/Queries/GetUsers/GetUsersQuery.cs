using Application.Abstractions.Messaging;
using Application.Common.Models;
using Application.Users.DTOs;

namespace Application.Users.Queries.GetUsers;

public sealed record GetUsersQuery(
    Guid? CompanyId,
    int PageSize,
    int PageNumber
) : IQuery<PaginatedResponse<UserResponse>>;