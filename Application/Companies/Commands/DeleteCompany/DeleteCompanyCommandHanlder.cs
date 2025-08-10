using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using MediatR;

namespace Application.Companies.Commands.DeleteCompany;

public class DeleteCompanyCommandHanlder: ICommandHandler<DeleteCompanyCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICompanyRepository _companyRepository;

    public DeleteCompanyCommandHanlder(IUnitOfWork unitOfWork, ICompanyRepository companyRepository)
    {
        _unitOfWork = unitOfWork;
        _companyRepository = companyRepository;
    }

    public async Task<Unit> Handle(DeleteCompanyCommand request, CancellationToken cancellationToken)
    {
        // 2. Put "IsDeleted" property in true
        await _companyRepository.DeleteAsync(request.Id);
        // 3. Commits the changes to the database.
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}