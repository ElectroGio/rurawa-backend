using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Companies.Commands.DeleteCompany;

public record DeleteCompanyCommand(Guid Id) : ICommand<Unit>;