using Application.Abstractions.Messaging;
using Application.Companies.DTOs;

namespace Application.Companies.Queries.GetCompanyById;

public sealed record GetCompanyByIdQuery(Guid Id) : IQuery<CompanyResponse>
{
}