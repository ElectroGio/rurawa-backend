using Application.Abstractions.Messaging;
using Application.Groups.DTOs;

namespace Application.Groups.Queries.GetGroups;

public sealed record GetGroupsQuery(Guid CompanyId) : IQuery<List<GroupResponse>>;
