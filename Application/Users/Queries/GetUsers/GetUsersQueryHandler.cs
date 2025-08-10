using Application.Abstractions.Messaging;
using Dapper;
using System.Data;
using Application.Common.Models;
using Application.Users.DTOs;

namespace Application.Users.Queries.GetUsers;

public sealed class GetUsersQueryHandler : IQueryHandler<GetUsersQuery, PaginatedResponse<UserResponse>>
{
    private readonly IDbConnection _dbConnection;

    public GetUsersQueryHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<PaginatedResponse<UserResponse>> Handle(GetUsersQuery request,
        CancellationToken cancellationToken)
    {
        const string sql = @"
            SELECT ""Id"", ""FirstName"", ""LastName"", ""CompanyId""
            FROM ""Users""
            WHERE (@CompanyId IS NULL OR ""CompanyId"" = @CompanyId)
            AND ""IsDeleted"" = false
            LIMIT @PageSize OFFSET @Offset;

            SELECT COUNT(*) 
            FROM ""Users""
            WHERE (@CompanyId IS NULL OR ""CompanyId"" = @CompanyId);";

        using var multi = await _dbConnection.QueryMultipleAsync(sql, new
        {
            request.CompanyId,
            request.PageSize,
            Offset = (request.PageNumber - 1) * request.PageSize
        });

        var users = (await multi.ReadAsync<UserResponse>()).ToList();
        var totalCount = await multi.ReadFirstAsync<int>();

        return new PaginatedResponse<UserResponse>(users, totalCount, request.PageSize, request.PageNumber);
    }
}