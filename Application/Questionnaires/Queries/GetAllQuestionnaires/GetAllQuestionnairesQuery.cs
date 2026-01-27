using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;

namespace Application.Questionnaires.Queries.GetAllQuestionnaires;

public sealed record GetAllQuestionnairesQuery(Guid CompanyId) 
    : IQuery<List<QuestionnaireResponse>>;
