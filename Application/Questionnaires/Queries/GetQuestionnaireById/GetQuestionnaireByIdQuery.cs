using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;

namespace Application.Questionnaires.Queries.GetQuestionnaireById;

public sealed record GetQuestionnaireByIdQuery(Guid QuestionnaireId) 
    : IQuery<QuestionnaireDetailResponse>;
