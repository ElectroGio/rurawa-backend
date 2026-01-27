using Application.Abstractions.Messaging;
using Application.Interfaces;
using Domain.Abstractions;
using Domain.Entities;
using System.Text.Json;

namespace Application.Questionnaires.Commands.SubmitQuestionnaireResponse;

internal sealed class SubmitQuestionnaireResponseCommandHandler 
    : ICommandHandler<SubmitQuestionnaireResponseCommand, Guid>
{
    private readonly IQuestionnaireRepository _questionnaireRepository;
    private readonly IUnitOfWork _unitOfWork;

    public SubmitQuestionnaireResponseCommandHandler(
        IQuestionnaireRepository questionnaireRepository,
        IUnitOfWork unitOfWork)
    {
        _questionnaireRepository = questionnaireRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(
        SubmitQuestionnaireResponseCommand request, 
        CancellationToken cancellationToken)
    {
        var questionnaire = await _questionnaireRepository.GetByIdWithQuestionsAsync(
            request.QuestionnaireId);

        if (questionnaire == null)
        {
            throw new InvalidOperationException(
                $"Questionnaire with ID '{request.QuestionnaireId}' not found.");
        }

        var response = new QuestionnaireResponse(
            request.QuestionnaireId,
            request.RespondentUserId);

        // Set participant tracking data
        if (request.Request.ValidationDateTime.HasValue)
        {
            response.SetValidationDateTime(request.Request.ValidationDateTime.Value);
        }

        if (!string.IsNullOrEmpty(request.Request.Location))
        {
            response.SetLocation(
                request.Request.Location,
                request.Request.Latitude,
                request.Request.Longitude);
        }

        if (!string.IsNullOrEmpty(request.Request.PhotoUrl))
        {
            response.SetPhotoUrl(request.Request.PhotoUrl);
        }

        if (!string.IsNullOrEmpty(request.Request.TrainerSignatureUrl))
        {
            response.SetTrainerSignature(request.Request.TrainerSignatureUrl);
        }

        // Add answers
        decimal totalScore = 0;
        decimal maxPossibleScore = 0;

        foreach (var answerDto in request.Request.Answers)
        {
            var question = questionnaire.Questions.FirstOrDefault(q => q.Id == answerDto.QuestionId);
            if (question == null) continue;

            var answer = new QuestionnaireAnswer(response.Id, answerDto.QuestionId);

            // Set answer based on question type
            switch (question.Type)
            {
                case QuestionType.ShortAnswer:
                case QuestionType.LongAnswer:
                    if (!string.IsNullOrEmpty(answerDto.TextAnswer))
                    {
                        answer.SetTextAnswer(answerDto.TextAnswer);
                    }
                    break;

                case QuestionType.SingleChoice:
                case QuestionType.Dropdown:
                    if (answerDto.SelectedOptionId.HasValue)
                    {
                        answer.SetSingleChoiceAnswer(answerDto.SelectedOptionId.Value);
                        
                        // Check if correct for grading
                        var selectedOption = question.Options
                            .FirstOrDefault(o => o.Id == answerDto.SelectedOptionId.Value);
                        if (selectedOption != null && question.Points.HasValue)
                        {
                            maxPossibleScore += question.Points.Value;
                            if (selectedOption.IsCorrect)
                            {
                                answer.SetGrade(question.Points.Value, true);
                                totalScore += question.Points.Value;
                            }
                            else
                            {
                                answer.SetGrade(0, false);
                            }
                        }
                    }
                    break;

                case QuestionType.MultipleChoice:
                    if (answerDto.MultipleOptionIds != null && answerDto.MultipleOptionIds.Any())
                    {
                        var json = JsonSerializer.Serialize(answerDto.MultipleOptionIds);
                        answer.SetMultipleChoiceAnswer(json);
                        
                        // Check if correct for grading
                        if (question.Points.HasValue)
                        {
                            maxPossibleScore += question.Points.Value;
                            var correctOptionIds = question.Options
                                .Where(o => o.IsCorrect)
                                .Select(o => o.Id)
                                .ToHashSet();
                            var selectedIds = answerDto.MultipleOptionIds.ToHashSet();
                            
                            if (correctOptionIds.SetEquals(selectedIds))
                            {
                                answer.SetGrade(question.Points.Value, true);
                                totalScore += question.Points.Value;
                            }
                            else
                            {
                                answer.SetGrade(0, false);
                            }
                        }
                    }
                    break;

                case QuestionType.LinearScale:
                case QuestionType.Rating:
                    if (answerDto.NumericAnswer.HasValue)
                    {
                        answer.SetNumericAnswer(answerDto.NumericAnswer.Value);
                    }
                    break;

                case QuestionType.Date:
                case QuestionType.Time:
                    if (answerDto.DateTimeAnswer.HasValue)
                    {
                        answer.SetDateTimeAnswer(answerDto.DateTimeAnswer.Value);
                    }
                    break;

                case QuestionType.FileUpload:
                    if (!string.IsNullOrEmpty(answerDto.FileUrl))
                    {
                        answer.SetFileUrl(answerDto.FileUrl);
                    }
                    break;
            }

            response.AddAnswer(answer);
        }

        // Calculate score if applicable
        if (maxPossibleScore > 0)
        {
            response.CalculateScore(totalScore, maxPossibleScore);
        }

        response.Complete();

        await _questionnaireRepository.AddResponseAsync(response);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return response.Id;
    }
}
