using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;
using Domain.Abstractions;

namespace Application.Questionnaires.Queries.GetQuestionnaireResponses;

internal sealed class GetQuestionnaireResponsesQueryHandler 
    : IQueryHandler<GetQuestionnaireResponsesQuery, List<ResponseSummaryResponse>>
{
    private readonly IQuestionnaireRepository _questionnaireRepository;

    public GetQuestionnaireResponsesQueryHandler(IQuestionnaireRepository questionnaireRepository)
    {
        _questionnaireRepository = questionnaireRepository;
    }

    public async Task<List<ResponseSummaryResponse>> Handle(
        GetQuestionnaireResponsesQuery request, 
        CancellationToken cancellationToken)
    {
        var responses = await _questionnaireRepository.GetResponsesByQuestionnaireIdAsync(request.QuestionnaireId);

        return responses.Select(r => new ResponseSummaryResponse(
            r.Id,
            r.QuestionnaireId,
            r.Questionnaire.Title,
            r.RespondentUserId,
            $"{r.RespondentUser.FirstName} {r.RespondentUser.LastName}",
            r.StartedAt,
            r.CompletedAt,
            r.IsCompleted,
            r.TotalScore,
            r.MaxPossibleScore,
            r.Location,
            r.Created
        )).ToList();
    }
}
