using Application.Abstractions.Messaging;
using Application.Users.DTOs;

namespace Application.Users.Queries.GetUserById;

public sealed record GetUserByIdQuery(Guid Id) : IQuery<UserResponse>
{
}