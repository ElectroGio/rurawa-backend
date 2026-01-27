namespace Application.Questionnaires.DTOs;

public sealed record ResponseSummaryResponse(
    Guid Id,
    Guid QuestionnaireId,
    string QuestionnaireTitle,
    Guid RespondentUserId,
    string RespondentUserName,
    DateTime StartedAt,
    DateTime? CompletedAt,
    bool IsCompleted,
    decimal? TotalScore,
    decimal? MaxPossibleScore,
    string? Location,
    DateTime CreatedAt
);

public sealed record ResponseDetailResponse(
    Guid Id,
    Guid QuestionnaireId,
    string QuestionnaireTitle,
    Guid RespondentUserId,
    string RespondentUserName,
    DateTime StartedAt,
    DateTime? CompletedAt,
    bool IsCompleted,
    DateTime? ValidationDateTime,
    string? Location,
    double? Latitude,
    double? Longitude,
    string? PhotoUrl,
    string? TrainerSignatureUrl,
    decimal? TotalScore,
    decimal? MaxPossibleScore,
    List<AnswerResponse> Answers,
    DateTime CreatedAt
);

public sealed record AnswerResponse(
    Guid Id,
    Guid QuestionId,
    string QuestionText,
    string? TextAnswer,
    Guid? SelectedOptionId,
    string? SelectedOptionText,
    List<string>? MultipleOptionsText,
    int? NumericAnswer,
    DateTime? DateTimeAnswer,
    string? FileUrl,
    decimal? PointsAwarded,
    bool? IsCorrect
);
