using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;
using Domain.Abstractions;

namespace Application.Questionnaires.Queries.GetAllQuestionnaires;

internal sealed class GetAllQuestionnairesQueryHandler 
    : IQueryHandler<GetAllQuestionnairesQuery, List<QuestionnaireResponse>>
{
    private readonly IQuestionnaireRepository _questionnaireRepository;

    public GetAllQuestionnairesQueryHandler(IQuestionnaireRepository questionnaireRepository)
    {
        _questionnaireRepository = questionnaireRepository;
    }

    public async Task<List<QuestionnaireResponse>> Handle(
        GetAllQuestionnairesQuery request, 
        CancellationToken cancellationToken)
    {
        var questionnaires = await _questionnaireRepository.GetByCompanyIdAsync(request.CompanyId);

        return questionnaires.Select(q => new QuestionnaireResponse(
            q.Id,
            q.Title,
            q.Description,
            q.CompanyId,
            q.CreatedByUserId,
            $"{q.CreatedByUser.FirstName} {q.CreatedByUser.LastName}",
            q.IsTemplate,
            q.IsActive,
            q.Questions.Count,
            q.Responses.Count,
            q.Created,
            q.Modified
        )).ToList();
    }
}
