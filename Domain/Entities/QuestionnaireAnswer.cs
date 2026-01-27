using Domain.Entities.Base;

namespace Domain.Entities;

public class QuestionnaireAnswer : DomainObject
{
    public Guid QuestionnaireResponseId { get; private set; }
    public virtual QuestionnaireResponse QuestionnaireResponse { get; private set; }
    
    public Guid QuestionId { get; private set; }
    public virtual Question Question { get; private set; }
    
    // For text-based answers
    public string? TextAnswer { get; private set; }
    
    // For choice-based answers (single or multiple)
    public Guid? SelectedOptionId { get; private set; }
    public virtual QuestionOption? SelectedOption { get; private set; }
    
    // For multiple choice answers (stores multiple option IDs as JSON)
    public string? MultipleOptionsJson { get; private set; }
    
    // For numeric answers (scale, rating)
    public int? NumericAnswer { get; private set; }
    
    // For date/time answers
    public DateTime? DateTimeAnswer { get; private set; }
    
    // For file uploads
    public string? FileUrl { get; private set; }
    
    // Grading
    public decimal? PointsAwarded { get; private set; }
    public bool? IsCorrect { get; private set; }

    private QuestionnaireAnswer()
    {
    }

    public QuestionnaireAnswer(
        Guid questionnaireResponseId,
        Guid questionId)
    {
        QuestionnaireResponseId = questionnaireResponseId;
        QuestionId = questionId;
    }

    public void SetTextAnswer(string textAnswer)
    {
        TextAnswer = textAnswer;
    }

    public void SetSingleChoiceAnswer(Guid selectedOptionId)
    {
        SelectedOptionId = selectedOptionId;
    }

    public void SetMultipleChoiceAnswer(string multipleOptionsJson)
    {
        MultipleOptionsJson = multipleOptionsJson;
    }

    public void SetNumericAnswer(int numericAnswer)
    {
        NumericAnswer = numericAnswer;
    }

    public void SetDateTimeAnswer(DateTime dateTimeAnswer)
    {
        DateTimeAnswer = dateTimeAnswer;
    }

    public void SetFileUrl(string fileUrl)
    {
        FileUrl = fileUrl;
    }

    public void SetGrade(decimal pointsAwarded, bool isCorrect)
    {
        PointsAwarded = pointsAwarded;
        IsCorrect = isCorrect;
    }
}
