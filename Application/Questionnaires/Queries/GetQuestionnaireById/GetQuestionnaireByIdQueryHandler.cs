using Application.Abstractions.Messaging;
using Application.Questionnaires.DTOs;
using Domain.Abstractions;

namespace Application.Questionnaires.Queries.GetQuestionnaireById;

internal sealed class GetQuestionnaireByIdQueryHandler 
    : IQueryHandler<GetQuestionnaireByIdQuery, QuestionnaireDetailResponse>
{
    private readonly IQuestionnaireRepository _questionnaireRepository;

    public GetQuestionnaireByIdQueryHandler(IQuestionnaireRepository questionnaireRepository)
    {
        _questionnaireRepository = questionnaireRepository;
    }

    public async Task<QuestionnaireDetailResponse> Handle(
        GetQuestionnaireByIdQuery request, 
        CancellationToken cancellationToken)
    {
        var questionnaire = await _questionnaireRepository.GetByIdWithQuestionsAsync(request.QuestionnaireId);

        if (questionnaire == null)
        {
            throw new InvalidOperationException($"Questionnaire with ID '{request.QuestionnaireId}' not found.");
        }

        var questions = questionnaire.Questions.OrderBy(q => q.Order).Select(q => new QuestionResponse(
            q.Id,
            q.QuestionText,
            q.Description,
            q.Type,
            q.Order,
            q.IsRequired,
            q.MinScale,
            q.MaxScale,
            q.MinScaleLabel,
            q.MaxScaleLabel,
            q.MaxRating,
            q.Points,
            q.Options.OrderBy(o => o.Order).Select(o => new QuestionOptionResponse(
                o.Id,
                o.OptionText,
                o.Order,
                o.IsCorrect
            )).ToList()
        )).ToList();

        return new QuestionnaireDetailResponse(
            questionnaire.Id,
            questionnaire.Title,
            questionnaire.Description,
            questionnaire.CompanyId,
            questionnaire.CreatedByUserId,
            $"{questionnaire.CreatedByUser.FirstName} {questionnaire.CreatedByUser.LastName}",
            questionnaire.AllowResponseEditing,
            questionnaire.DisableAutoSave,
            questionnaire.LimitToOneResponse,
            questionnaire.ShowProgressInRealTime,
            questionnaire.RandomizeQuestionOrder,
            questionnaire.RequireValidationDateTime,
            questionnaire.RequireLocation,
            questionnaire.RequirePhotoUpload,
            questionnaire.RequireTrainerSignature,
            questionnaire.GenerateParticipantList,
            questionnaire.AllowEditAfterSubmission,
            questionnaire.SendResponseCopyToParticipants,
            questionnaire.IsTemplate,
            questionnaire.IsActive,
            questions,
            questionnaire.Created,
            questionnaire.Modified
        );
    }
}
