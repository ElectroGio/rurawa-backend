using Application.Abstractions.Messaging;
using Dapper;
using Domain.Exceptions;
using System.Data;
using Application.Users.DTOs;
using Application.Users.Queries.GetUserById;

namespace Application.Users.Queries.GetById;

public sealed class GetUserQueryHandler : IQueryHandler<GetUserByIdQuery, UserResponse>
{
    private readonly IDbConnection _dbConnection;

    public GetUserQueryHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<UserResponse> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        const string sql = @"
            SELECT ""Id"", ""FirstName"", ""LastName"", ""CompanyId"", ""PhoneNumber"", ""CountryCode"", ""BloodType"", ""City"", ""DateOfBirth"", ""Profession"", ""State""
            FROM ""Users""
            WHERE ""Id"" = @Id";

        var user = await _dbConnection.QueryFirstOrDefaultAsync<UserResponse>(sql, new { request.Id });

        if (user is null)
        {
            throw new UserNotFoundException(request.Id);
        }

        return user;
    }
}