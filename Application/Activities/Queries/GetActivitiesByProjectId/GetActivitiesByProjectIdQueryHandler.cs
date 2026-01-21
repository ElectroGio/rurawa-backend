using System.Data;
using Application.Abstractions.Messaging;
using Application.Activities.DTOs;
using Dapper;

namespace Application.Activities.Queries.GetActivitiesByProjectId;

public class GetActivitiesByProjectIdQueryHandler : IQueryHandler<GetActivitiesByProjectIdQuery, List<ActivityResponse>>
{
    private readonly IDbConnection _dbConnection;

    public GetActivitiesByProjectIdQueryHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<List<ActivityResponse>> Handle(GetActivitiesByProjectIdQuery request, CancellationToken cancellationToken)
    {
        const string sql = @"
            SELECT 
                ""Id"", 
                ""Name"", 
                ""Description"", 
                ""Type"", 
                ""StartDate"", 
                ""EndDate"", 
                ""ProjectId""
            FROM ""Activities""
            WHERE ""ProjectId"" = @ProjectId
            ORDER BY ""StartDate"" DESC";

        var activities = await _dbConnection.QueryAsync<ActivityResponse>(sql, new { request.ProjectId });
        return activities.ToList();
    }
}
