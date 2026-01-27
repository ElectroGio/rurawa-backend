using Domain.Entities.Base;

namespace Domain.Entities;

public class QuestionnaireResponse : DomainObject
{
    public Guid QuestionnaireId { get; private set; }
    public virtual Questionnaire Questionnaire { get; private set; }
    
    public Guid RespondentUserId { get; private set; }
    public virtual User RespondentUser { get; private set; }
    
    public DateTime StartedAt { get; private set; }
    public DateTime? CompletedAt { get; private set; }
    public bool IsCompleted { get; private set; }
    
    // Participant tracking data
    public DateTime? ValidationDateTime { get; private set; }
    public string? Location { get; private set; }
    public double? Latitude { get; private set; }
    public double? Longitude { get; private set; }
    public string? PhotoUrl { get; private set; }
    public string? TrainerSignatureUrl { get; private set; }
    
    // Grading
    public decimal? TotalScore { get; private set; }
    public decimal? MaxPossibleScore { get; private set; }
    
    private readonly List<QuestionnaireAnswer> _answers = new();
    public IReadOnlyCollection<QuestionnaireAnswer> Answers => _answers.AsReadOnly();

    private QuestionnaireResponse()
    {
    }

    public QuestionnaireResponse(
        Guid questionnaireId,
        Guid respondentUserId)
    {
        QuestionnaireId = questionnaireId;
        RespondentUserId = respondentUserId;
        StartedAt = DateTime.UtcNow;
        IsCompleted = false;
    }

    public void AddAnswer(QuestionnaireAnswer answer)
    {
        _answers.Add(answer);
    }

    public void Complete()
    {
        IsCompleted = true;
        CompletedAt = DateTime.UtcNow;
    }

    public void SetValidationDateTime(DateTime validationDateTime)
    {
        ValidationDateTime = validationDateTime;
    }

    public void SetLocation(string location, double? latitude, double? longitude)
    {
        Location = location;
        Latitude = latitude;
        Longitude = longitude;
    }

    public void SetPhotoUrl(string photoUrl)
    {
        PhotoUrl = photoUrl;
    }

    public void SetTrainerSignature(string signatureUrl)
    {
        TrainerSignatureUrl = signatureUrl;
    }

    public void CalculateScore(decimal totalScore, decimal maxPossibleScore)
    {
        TotalScore = totalScore;
        MaxPossibleScore = maxPossibleScore;
    }
}
