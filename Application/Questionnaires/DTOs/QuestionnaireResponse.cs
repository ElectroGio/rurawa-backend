namespace Application.Questionnaires.DTOs;

public sealed record QuestionnaireResponse(
    Guid Id,
    string Title,
    string? Description,
    Guid CompanyId,
    Guid CreatedByUserId,
    string CreatedByUserName,
    bool IsTemplate,
    bool IsActive,
    int QuestionCount,
    int ResponseCount,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
