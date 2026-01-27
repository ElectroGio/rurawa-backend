using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;

namespace Application.Questionnaires.Commands.CreateQuestionnaire;

internal sealed class CreateQuestionnaireCommandHandler : ICommandHandler<CreateQuestionnaireCommand, Guid>
{
    private readonly IQuestionnaireRepository _questionnaireRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateQuestionnaireCommandHandler(
        IQuestionnaireRepository questionnaireRepository,
        IUnitOfWork unitOfWork)
    {
        _questionnaireRepository = questionnaireRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateQuestionnaireCommand request, CancellationToken cancellationToken)
    {
        var questionnaire = new Questionnaire(
            request.Request.Title,
            request.CompanyId,
            request.CreatedByUserId,
            request.Request.Description,
            request.Request.IsTemplate);

        // Update configuration
        questionnaire.UpdateConfiguration(
            request.Request.AllowResponseEditing,
            request.Request.DisableAutoSave,
            request.Request.LimitToOneResponse,
            request.Request.ShowProgressInRealTime,
            request.Request.RandomizeQuestionOrder);

        questionnaire.UpdateParticipantTracking(
            request.Request.RequireValidationDateTime,
            request.Request.RequireLocation,
            request.Request.RequirePhotoUpload,
            request.Request.RequireTrainerSignature);

        questionnaire.UpdateParticipantManagement(
            request.Request.GenerateParticipantList,
            request.Request.AllowEditAfterSubmission,
            request.Request.SendResponseCopyToParticipants);

        // Add questions
        foreach (var questionDto in request.Request.Questions)
        {
            var question = new Question(
                questionnaire.Id,
                questionDto.QuestionText,
                questionDto.Type,
                questionDto.Order,
                questionDto.IsRequired,
                questionDto.Description,
                questionDto.Points);

            // Configure special question types
            if (questionDto.Type == QuestionType.LinearScale && 
                questionDto.MinScale.HasValue && 
                questionDto.MaxScale.HasValue)
            {
                question.ConfigureLinearScale(
                    questionDto.MinScale.Value,
                    questionDto.MaxScale.Value,
                    questionDto.MinScaleLabel,
                    questionDto.MaxScaleLabel);
            }

            if (questionDto.Type == QuestionType.Rating && questionDto.MaxRating.HasValue)
            {
                question.ConfigureRating(questionDto.MaxRating.Value);
            }

            // Add options for choice-based questions
            if (questionDto.Type == QuestionType.SingleChoice || 
                questionDto.Type == QuestionType.MultipleChoice || 
                questionDto.Type == QuestionType.Dropdown)
            {
                foreach (var optionDto in questionDto.Options)
                {
                    var option = new QuestionOption(
                        question.Id,
                        optionDto.OptionText,
                        optionDto.Order,
                        optionDto.IsCorrect);
                    question.AddOption(option);
                }
            }

            questionnaire.AddQuestion(question);
        }

        await _questionnaireRepository.AddAsync(questionnaire);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return questionnaire.Id;
    }
}
