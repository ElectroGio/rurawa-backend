using Application.Abstractions.Messaging;
using MediatR;

namespace Application.Questionnaires.Commands.DeleteQuestionnaire;

public sealed record DeleteQuestionnaireCommand(Guid QuestionnaireId) : ICommand<Unit>;
