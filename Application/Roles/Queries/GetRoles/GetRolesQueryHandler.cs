using Application.Abstractions.Messaging;
using Dapper;
using System.Data;
using Application.Roles.DTOs;

namespace Application.Roles.Queries.GetRoles;

public sealed class GetRolesQueryHandler : IQueryHandler<GetRolesQuery, List<RoleResponse>>
{
    private readonly IDbConnection _dbConnection;

    public GetRolesQueryHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<List<RoleResponse>> Handle(GetRolesQuery request,
        CancellationToken cancellationToken)
    {
        const string sql = @"
            SELECT ""Id"", ""Name""
            FROM ""Roles""
            WHERE ""CompanyId"" = @CompanyId;";

        var roles = await _dbConnection.QueryAsync<RoleResponse>(sql, new { request.CompanyId });

        return roles.ToList();
    }
}