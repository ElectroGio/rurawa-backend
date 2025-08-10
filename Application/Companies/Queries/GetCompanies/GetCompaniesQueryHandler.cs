

using System.Data;
using Application.Abstractions.Messaging;
using Application.Common.Models;
using Application.Companies.DTOs;
using Dapper;

namespace Application.Companies.Queries.GetCompanies;

public sealed class GetCompaniesQueryHandler: IQueryHandler<GetCompaniesQuery, PaginatedResponse<CompanyResponse>>
{
    private readonly IDbConnection _dbConnection;

    public GetCompaniesQueryHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }


    public async Task<PaginatedResponse<CompanyResponse>> Handle(GetCompaniesQuery request, CancellationToken cancellationToken)
    {
        // 1. Create the SQL query with pagination.
        const string sql = @"
            SELECT ""Id"", ""Name"", ""TaxId"", ""BusinessCategory"", ""BusinessSector"", 
                   ""EmployeeSize"", ""Street"", ""City"", ""State"", ""Country"",
                   ""MainCrops"", ""PersonType"", ""ProfileDescription"", ""ReasonForUse""
            FROM ""Companies""
            WHERE ""IsDeleted"" = false
            LIMIT @PageSize OFFSET @Offset;

            SELECT COUNT(*) 
            FROM ""Companies""";

        // 2. Execute the query
        using var multi = await _dbConnection.QueryMultipleAsync(sql, new
        {
            request.PageSize,
            Offset = (request.PageNumber - 1) * request.PageSize
        });

        var companies = (await multi.ReadAsync<CompanyResponse>()).ToList();
        var totalCount = await multi.ReadFirstAsync<int>();

        // 3. Parse the information and return it.
        return new PaginatedResponse<CompanyResponse>(companies, totalCount, request.PageSize, request.PageNumber);
    }
}