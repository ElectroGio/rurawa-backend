using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;
using Domain.Abstractions;
using Mapster;

namespace Application.Questionnaires.Queries.GetTemplates;

internal sealed class GetTemplatesQueryHandler : IQueryHandler<GetTemplatesQuery, List<QuestionnaireResponse>>
{
    private readonly IQuestionnaireRepository _questionnaireRepository;

    public GetTemplatesQueryHandler(IQuestionnaireRepository questionnaireRepository)
    {
        _questionnaireRepository = questionnaireRepository;
    }

    public async Task<List<QuestionnaireResponse>> Handle(GetTemplatesQuery request, CancellationToken cancellationToken)
    {
        var templates = await _questionnaireRepository.GetTemplatesAsync();

        return templates.Select(t => new QuestionnaireResponse(
            t.Id,
            t.Title,
            t.Description,
            t.CompanyId,
            t.CreatedByUserId,
            $"{t.CreatedByUser?.FirstName} {t.CreatedByUser?.LastName}",
            t.IsTemplate,
            t.IsActive,
            t.Questions.Count,
            t.Responses.Count,
            t.Created,
            t.Modified
        )).ToList();
    }
}
