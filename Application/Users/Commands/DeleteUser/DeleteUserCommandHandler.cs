using Application.Abstractions.Messaging;
using Application.Interfaces;
using Application.Projects.Commands.DeleteProject;
using Domain.Abstractions;
using MediatR;

namespace Application.Users.Commands.DeleteUser;

public class DeleteUserCommandHandler: ICommandHandler<DeleteUserCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IUserRepository _userRepository;

    public DeleteUserCommandHandler(IUnitOfWork unitOfWork, IUserRepository userRepository)
    {
        _unitOfWork = unitOfWork;
        _userRepository = userRepository;
    }

    public async Task<Unit> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        // 2. Put "IsDeleted" property in true
        await _userRepository.DeleteAsync(request.Id);
        // 3. Commits the changes to the database.
        await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}