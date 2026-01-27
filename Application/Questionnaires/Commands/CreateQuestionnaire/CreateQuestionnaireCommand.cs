using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;

namespace Application.Questionnaires.Commands.CreateQuestionnaire;

public sealed record CreateQuestionnaireCommand(
    CreateQuestionnaireRequest Request,
    Guid CompanyId,
    Guid CreatedByUserId
) : ICommand<Guid>;
