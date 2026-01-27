using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;

namespace Application.Questionnaires.Queries.GetQuestionnaireResponses;

public sealed record GetQuestionnaireResponsesQuery(Guid QuestionnaireId) 
    : IQuery<List<ResponseSummaryResponse>>;
