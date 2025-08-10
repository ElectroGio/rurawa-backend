using System.Data;
using Application.Abstractions.Messaging;
using Application.Projects.DTOs;
using Application.Projects.Queries.GetProjectById;
using Dapper;
using Domain.Exceptions;

namespace Application.Activities.Queries.GetActivityById;

public class GetActivityByIdQueryHandler : IQueryHandler<GetActivityByIdQuery, ProjectResponse>
{
    private readonly IDbConnection _dbConnection;

    public GetActivityByIdQueryHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }


    public async Task<ProjectResponse> Handle(GetActivityByIdQuery request, CancellationToken cancellationToken)
    {
        // 1. Create the search query.
        const string sql = @"
        SELECT     ""Id"", 
        ""Name"", 
        ""Description"", 
        ""StartDate"", 
        ""EndDate"", 
        ""Type""
        FROM ""Activities""
        WHERE ""Id"" = @Id";

        // 2. Executes the SQL query using Dapper and maps the result to a `ProjectResponse` object.
        var activity = await _dbConnection.QueryFirstOrDefaultAsync<ProjectResponse>(sql, new { request.Id });

        // 3. If no activity was found and throws an exception.
        if (activity is null)
        {
            throw new ActivityNotFoundException(request.Id);
        }

        return activity;
    }
}