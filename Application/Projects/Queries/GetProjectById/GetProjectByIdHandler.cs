using System.Data;
using Application.Abstractions.Messaging;
using Application.Projects.DTOs;
using Dapper;
using Domain.Exceptions;

namespace Application.Projects.Queries.GetProjectById;

public class GetProjectByIdHandler : IQueryHandler<GetProjectByIdQuery, ProjectResponse>
{
    private readonly IDbConnection _dbConnection;

    public GetProjectByIdHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<ProjectResponse> Handle(GetProjectByIdQuery request, CancellationToken cancellationToken)
    {
        // 1. Create the search query.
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
        WHERE ""Id"" = @Id";

        // 2. Executes the SQL query using Dapper and maps the result to a `ProjectResponse` object.
        var project = await _dbConnection.QueryFirstOrDefaultAsync<ProjectResponse>(sql, new { request.Id });

        // 3. If no project was found and throws an exception.
        if (project is null)
        {
            throw new UserNotFoundException(request.Id);
        }

        return project;
    }
}