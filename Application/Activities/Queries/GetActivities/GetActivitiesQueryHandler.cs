using System.Data;
using Application.Abstractions.Messaging;
using Application.Activities.DTOs;
using Application.Common.Models;
using Application.Projects.DTOs;
using Dapper;

namespace Application.Activities.Queries.GetActivities;

public class GetActivitiesQueryHandler: IQueryHandler<GetActivitiesQuery, PaginatedResponse<ActivityResponse>>
{
    private readonly IDbConnection _dbConnection;

    public GetActivitiesQueryHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<PaginatedResponse<ActivityResponse>> Handle(GetActivitiesQuery request, CancellationToken cancellationToken)
    {
        // 1. Create the SQL query with pagination.
        const string sql = @"
            SELECT     ""Id"", 
            ""Name"", 
            ""Description"", 
            ""Type"",
            ""StartDate"", 
            ""EndDate"" 
            FROM ""Activities""
            LIMIT @PageSize OFFSET @Offset;

            SELECT COUNT(*) 
            FROM ""Activities""
            ";
        
        // 2. Execute the query
        using var multi = await _dbConnection.QueryMultipleAsync(sql, new
        {
            request.PageSize,
            Offset = (request.PageNumber - 1) * request.PageSize
        });
        
        var activities = (await multi.ReadAsync<ActivityResponse>()).ToList();
        var totalCount = await multi.ReadFirstAsync<int>();
        
        // 3. Parse the information and return it.
        return new PaginatedResponse<ActivityResponse>(activities, totalCount, request.PageSize, request.PageNumber);
    }
}