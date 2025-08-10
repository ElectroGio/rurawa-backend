using Application.Abstractions.Messaging;
using Application.Common.Models;
using Application.Companies.DTOs;

namespace Application.Companies.Queries.GetCompanies;

public sealed record GetCompaniesQuery(
    int PageSize,
    int PageNumber
) : IQuery<PaginatedResponse<CompanyResponse>>;