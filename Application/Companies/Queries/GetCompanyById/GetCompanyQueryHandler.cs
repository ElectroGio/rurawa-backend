using Application.Abstractions.Messaging;
using Dapper;
using Domain.Exceptions;
using System.Data;
using Application.Companies.DTOs;

namespace Application.Companies.Queries.GetCompanyById;

public sealed class GetCompanyQueryHandler : IQueryHandler<GetCompanyByIdQuery, CompanyResponse>
{
    private readonly IDbConnection _dbConnection;

    public GetCompanyQueryHandler(IDbConnection dbConnection)
    {
        _dbConnection = dbConnection;
    }

    public async Task<CompanyResponse> Handle(GetCompanyByIdQuery request, CancellationToken cancellationToken)
    {
        const string sql = @"SELECT ""Id"", ""Name"", ""TaxId"", ""BusinessCategory"", ""BusinessSector"", ""EmployeeSize""
                             FROM ""Companies""
                             WHERE ""Id"" = @Id";

        var company = await _dbConnection.QueryFirstOrDefaultAsync<CompanyResponse>(sql, new { request.Id });

        if (company is null)
        {
            throw new CompanyNotFoundException(request.Id);
        }

        return company;
    }
}