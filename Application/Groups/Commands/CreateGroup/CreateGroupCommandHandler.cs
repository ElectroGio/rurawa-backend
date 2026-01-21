using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.Groups.Commands.CreateGroup;

internal sealed class CreateGroupCommandHandler : ICommandHandler<CreateGroupCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IGroupRepository _groupRepository;
    private readonly ICompanyRepository _companyRepository;

    public CreateGroupCommandHandler(
        IUnitOfWork unitOfWork, 
        IGroupRepository groupRepository,
        ICompanyRepository companyRepository)
    {
        _unitOfWork = unitOfWork;
        _groupRepository = groupRepository;
        _companyRepository = companyRepository;
    }

    public async Task<Guid> Handle(CreateGroupCommand request, CancellationToken cancellationToken)
    {
        // Validate that company exists
        var company = await _companyRepository.GetByIdAsync(request.CompanyId);
        if (company == null)
        {
            throw new InvalidOperationException($"Company with ID '{request.CompanyId}' does not exist. Please ensure you are registered with a valid company.");
        }

        var group = new Group(request.Name, request.CompanyId, request.Description);
            
        await _groupRepository.AddAsync(group);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return group.Id;
    }
}
