namespace Application.Questionnaires.DTOs;

public sealed record QuestionnaireDetailResponse(
    Guid Id,
    string Title,
    string? Description,
    Guid CompanyId,
    Guid CreatedByUserId,
    string CreatedByUserName,
    bool AllowResponseEditing,
    bool DisableAutoSave,
    bool LimitToOneResponse,
    bool ShowProgressInRealTime,
    bool RandomizeQuestionOrder,
    bool RequireValidationDateTime,
    bool RequireLocation,
    bool RequirePhotoUpload,
    bool RequireTrainerSignature,
    bool GenerateParticipantList,
    bool AllowEditAfterSubmission,
    bool SendResponseCopyToParticipants,
    bool IsTemplate,
    bool IsActive,
    List<QuestionResponse> Questions,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
