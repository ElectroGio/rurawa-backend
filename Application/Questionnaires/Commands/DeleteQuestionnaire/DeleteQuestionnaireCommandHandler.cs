using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using MediatR;

namespace Application.Questionnaires.Commands.DeleteQuestionnaire;

internal sealed class DeleteQuestionnaireCommandHandler : ICommandHandler<DeleteQuestionnaireCommand, Unit>
{
    private readonly IQuestionnaireRepository _questionnaireRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteQuestionnaireCommandHandler(
        IQuestionnaireRepository questionnaireRepository,
        IUnitOfWork unitOfWork)
    {
        _questionnaireRepository = questionnaireRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteQuestionnaireCommand request, CancellationToken cancellationToken)
    {
        var questionnaire = await _questionnaireRepository.GetByIdAsync(request.QuestionnaireId);

        if (questionnaire == null)
        {
            throw new InvalidOperationException($"Questionnaire with ID '{request.QuestionnaireId}' not found.");
        }

        _questionnaireRepository.Delete(questionnaire);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}
