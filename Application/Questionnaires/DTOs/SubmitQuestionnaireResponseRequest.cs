namespace Application.Questionnaires.DTOs;

public sealed class SubmitQuestionnaireResponseRequest
{
    public Guid QuestionnaireId { get; set; }
    public List<SubmitAnswerRequest> Answers { get; set; } = new();
    
    // Participant tracking data
    public DateTime? ValidationDateTime { get; set; }
    public string? Location { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public string? PhotoUrl { get; set; }
    public string? TrainerSignatureUrl { get; set; }
}

public sealed class SubmitAnswerRequest
{
    public Guid QuestionId { get; set; }
    public string? TextAnswer { get; set; }
    public Guid? SelectedOptionId { get; set; }
    public List<Guid>? MultipleOptionIds { get; set; }
    public int? NumericAnswer { get; set; }
    public DateTime? DateTimeAnswer { get; set; }
    public string? FileUrl { get; set; }
}
