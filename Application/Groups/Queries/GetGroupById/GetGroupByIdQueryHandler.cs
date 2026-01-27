using Application.Abstractions.Messaging;
using Application.Groups.DTOs;
using Application.Users.DTOs;
using Domain.Abstractions;
using Mapster;

namespace Application.Groups.Queries.GetGroupById;

internal sealed class GetGroupByIdQueryHandler : IQueryHandler<GetGroupByIdQuery, GroupWithUsersResponse>
{
    private readonly IGroupRepository _groupRepository;

    public GetGroupByIdQueryHandler(IGroupRepository groupRepository)
    {
        _groupRepository = groupRepository;
    }

    public async Task<GroupWithUsersResponse> Handle(GetGroupByIdQuery request, CancellationToken cancellationToken)
    {
        var groupQuery = await _groupRepository.GetAsync(x => x.Id == request.GroupId, x=> x.Users);

        var group = groupQuery.FirstOrDefault();

        if (group == null)
        {
            throw new InvalidOperationException($"Group with ID '{request.GroupId}' not found.");
        }

        // Map users
        var users = group.Users.Select(u => u.Adapt<UserResponse>()).ToList();
        
        // Create response
        var groupResponse = new GroupWithUsersResponse(
            group.Id,
            group.Name,
            group.Description,
            group.CompanyId,
            users
        );

        return groupResponse;
    }
}
