using Application.Abstractions.Messaging;
using Application.Groups.DTOs;

namespace Application.Groups.Queries.GetGroupById;

public sealed record GetGroupByIdQuery(Guid GroupId) : IQuery<GroupWithUsersResponse>;
