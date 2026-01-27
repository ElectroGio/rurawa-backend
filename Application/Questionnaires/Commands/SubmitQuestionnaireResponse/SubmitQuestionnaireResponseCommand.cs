using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;

namespace Application.Questionnaires.Commands.SubmitQuestionnaireResponse;

public sealed record SubmitQuestionnaireResponseCommand(
    Guid QuestionnaireId,
    SubmitQuestionnaireResponseRequest Request,
    Guid RespondentUserId
) : ICommand<Guid>;
