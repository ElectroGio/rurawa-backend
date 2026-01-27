using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;

namespace Application.Questionnaires.Queries.GetTemplates;

public sealed record GetTemplatesQuery() : IQuery<List<QuestionnaireResponse>>;
