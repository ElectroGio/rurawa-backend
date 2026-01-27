using Domain.Entities;

namespace Application.Questionnaires.DTOs;

public sealed record QuestionResponse(
    Guid Id,
    string QuestionText,
    string? Description,
    QuestionType Type,
    int Order,
    bool IsRequired,
    int? MinScale,
    int? MaxScale,
    string? MinScaleLabel,
    string? MaxScaleLabel,
    int? MaxRating,
    decimal? Points,
    List<QuestionOptionResponse> Options
);

public sealed record QuestionOptionResponse(
    Guid Id,
    string OptionText,
    int Order,
    bool IsCorrect
);
