using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;
using MediatR;

namespace Application.Questionnaires.Commands.UpdateQuestionnaire;

internal sealed class UpdateQuestionnaireCommandHandler : ICommandHandler<UpdateQuestionnaireCommand, Unit>
{
    private readonly IQuestionnaireRepository _questionnaireRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateQuestionnaireCommandHandler(
        IQuestionnaireRepository questionnaireRepository,
        IUnitOfWork unitOfWork)
    {
        _questionnaireRepository = questionnaireRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(UpdateQuestionnaireCommand request, CancellationToken cancellationToken)
    {
        var questionnaire = await _questionnaireRepository.GetByIdWithQuestionsAsync(request.QuestionnaireId);

        if (questionnaire == null)
        {
            throw new InvalidOperationException($"Questionnaire with ID '{request.QuestionnaireId}' not found.");
        }

        // Update basic info
        questionnaire.UpdateBasicInfo(request.Request.Title, request.Request.Description);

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

        // Get existing question IDs
        var existingQuestionIds = questionnaire.Questions.Select(q => q.Id).ToHashSet();
        var requestQuestionIds = request.Request.Questions
            .Where(q => q.Id.HasValue)
            .Select(q => q.Id!.Value)
            .ToHashSet();

        // Remove questions that are no longer in the request
        var questionsToRemove = questionnaire.Questions
            .Where(q => !requestQuestionIds.Contains(q.Id))
            .ToList();

        foreach (var question in questionsToRemove)
        {
            questionnaire.RemoveQuestion(question);
        }

        // Update or add questions
        foreach (var questionDto in request.Request.Questions)
        {
            Question question;

            if (questionDto.Id.HasValue)
            {
                // Update existing question
                question = questionnaire.Questions.FirstOrDefault(q => q.Id == questionDto.Id.Value);
                if (question != null)
                {
                    question.UpdateQuestion(
                        questionDto.QuestionText,
                        questionDto.Description,
                        questionDto.IsRequired,
                        questionDto.Points);

                    question.UpdateOrder(questionDto.Order);

                    // Update special configurations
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

                    // Update options
                    question.ClearOptions();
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
                }
            }
            else
            {
                // Add new question
                question = new Question(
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

                // Add options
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
        }

        _questionnaireRepository.Update(questionnaire);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        
        return Unit.Value;
    }
}
