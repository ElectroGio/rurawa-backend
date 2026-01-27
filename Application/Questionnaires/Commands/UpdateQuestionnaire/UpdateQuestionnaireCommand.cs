using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;
using MediatR;

namespace Application.Questionnaires.Commands.UpdateQuestionnaire;

public sealed record UpdateQuestionnaireCommand(
    Guid QuestionnaireId,
    UpdateQuestionnaireRequest Request
) : ICommand<Unit>;
