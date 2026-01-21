using System.Data;
using Application.Abstractions.Messaging;
using Application.Common.Models;
using Application.Projects.DTOs;
using Dapper;

namespace Application.Projects.Queries.GetProjects;

public class GetProjectsQueryHandler : IQueryHandler<GetProjectsQuery, PaginatedResponse<ProjectResponse>>
{
    private readonly IDbConnection _dbConnection;

    public GetProjectsQueryHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<PaginatedResponse<ProjectResponse>> Handle(GetProjectsQuery request,
        CancellationToken cancellationToken)
    {
        // 1. Create the SQL query with pagination.
        const string sql = @"
            SELECT     ""Id"", 
            ""Name"", 
            ""Description"", 
            ""Location"", 
            ""StartDate"", 
            ""EndDate"", 
            ""ManagerId"", 
            ""CompanyId"",
            ""ImageUrl"", 
            ""State""
            FROM ""Projects""
            LIMIT @PageSize OFFSET @Offset;

            SELECT COUNT(*) 
            FROM ""Projects""
            ";

        // 2. Execute the query
        using var multi = await _dbConnection.QueryMultipleAsync(sql, new
        {
            request.PageSize,
            Offset = (request.PageNumber - 1) * request.PageSize
        });

        var projects = (await multi.ReadAsync<ProjectResponse>()).ToList();
        var totalCount = await multi.ReadFirstAsync<int>();

        // 3. Parse the information and return it.
        return new PaginatedResponse<ProjectResponse>(projects, totalCount, request.PageSize, request.PageNumber);
    }
}