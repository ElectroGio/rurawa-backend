using Domain.Entities;

namespace Application.Questionnaires.DTOs;

public sealed class UpdateQuestionnaireRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<UpdateQuestionRequest> Questions { get; set; } = new();
    
    // Configuration
    public bool AllowResponseEditing { get; set; }
    public bool DisableAutoSave { get; set; }
    public bool LimitToOneResponse { get; set; }
    public bool ShowProgressInRealTime { get; set; }
    public bool RandomizeQuestionOrder { get; set; }
    
    // Participant tracking
    public bool RequireValidationDateTime { get; set; }
    public bool RequireLocation { get; set; }
    public bool RequirePhotoUpload { get; set; }
    public bool RequireTrainerSignature { get; set; }
    
    // Participant management
    public bool GenerateParticipantList { get; set; }
    public bool AllowEditAfterSubmission { get; set; }
    public bool SendResponseCopyToParticipants { get; set; }
}

public sealed class UpdateQuestionRequest
{
    public Guid? Id { get; set; }  // Null for new questions
    public string QuestionText { get; set; } = string.Empty;
    public string? Description { get; set; }
    public QuestionType Type { get; set; }
    public int Order { get; set; }
    public bool IsRequired { get; set; }
    public decimal? Points { get; set; }
    
    // For LinearScale
    public int? MinScale { get; set; }
    public int? MaxScale { get; set; }
    public string? MinScaleLabel { get; set; }
    public string? MaxScaleLabel { get; set; }
    
    // For Rating
    public int? MaxRating { get; set; }
    
    // Options for choice-based questions
    public List<UpdateQuestionOptionRequest> Options { get; set; } = new();
}

public sealed class UpdateQuestionOptionRequest
{
    public Guid? Id { get; set; }  // Null for new options
    public string OptionText { get; set; } = string.Empty;
    public int Order { get; set; }
    public bool IsCorrect { get; set; }
}
