using Domain.Entities.Base;

namespace Domain.Entities;

public class Questionnaire : DomainObject
{
    public string Title { get; private set; }
    public string? Description { get; private set; }
    public Guid CompanyId { get; private set; }
    public virtual Company Company { get; private set; }
    public Guid CreatedByUserId { get; private set; }
    public virtual User CreatedByUser { get; private set; }
    
    // Configuration
    public bool AllowResponseEditing { get; private set; }
    public bool DisableAutoSave { get; private set; }
    public bool LimitToOneResponse { get; private set; }
    public bool ShowProgressInRealTime { get; private set; }
    public bool RandomizeQuestionOrder { get; private set; }
    
    // Participant tracking
    public bool RequireValidationDateTime { get; private set; }
    public bool RequireLocation { get; private set; }
    public bool RequirePhotoUpload { get; private set; }
    public bool RequireTrainerSignature { get; private set; }
    
    // Participant management
    public bool GenerateParticipantList { get; private set; }
    public bool AllowEditAfterSubmission { get; private set; }
    public bool SendResponseCopyToParticipants { get; private set; }
    
    public bool IsTemplate { get; private set; }
    public bool IsActive { get; private set; }
    
    private readonly List<Question> _questions = new();
    public IReadOnlyCollection<Question> Questions => _questions.AsReadOnly();
    
    private readonly List<QuestionnaireResponse> _responses = new();
    public IReadOnlyCollection<QuestionnaireResponse> Responses => _responses.AsReadOnly();

    private Questionnaire()
    {
    }

    public Questionnaire(
        string title,
        Guid companyId,
        Guid createdByUserId,
        string? description = null,
        bool isTemplate = false)
    {
        Title = title;
        Description = description;
        CompanyId = companyId;
        CreatedByUserId = createdByUserId;
        IsTemplate = isTemplate;
        IsActive = true;
        
        // Default configuration
        AllowResponseEditing = false;
        DisableAutoSave = false;
        LimitToOneResponse = true;
        ShowProgressInRealTime = true;
        RandomizeQuestionOrder = false;
        RequireValidationDateTime = true;
        RequireLocation = false;
        RequirePhotoUpload = false;
        RequireTrainerSignature = false;
        GenerateParticipantList = true;
        AllowEditAfterSubmission = false;
        SendResponseCopyToParticipants = false;
    }

    public void UpdateBasicInfo(string title, string? description)
    {
        Title = title;
        Description = description;
    }

    public void UpdateConfiguration(
        bool allowResponseEditing,
        bool disableAutoSave,
        bool limitToOneResponse,
        bool showProgressInRealTime,
        bool randomizeQuestionOrder)
    {
        AllowResponseEditing = allowResponseEditing;
        DisableAutoSave = disableAutoSave;
        LimitToOneResponse = limitToOneResponse;
        ShowProgressInRealTime = showProgressInRealTime;
        RandomizeQuestionOrder = randomizeQuestionOrder;
    }

    public void UpdateParticipantTracking(
        bool requireValidationDateTime,
        bool requireLocation,
        bool requirePhotoUpload,
        bool requireTrainerSignature)
    {
        RequireValidationDateTime = requireValidationDateTime;
        RequireLocation = requireLocation;
        RequirePhotoUpload = requirePhotoUpload;
        RequireTrainerSignature = requireTrainerSignature;
    }

    public void UpdateParticipantManagement(
        bool generateParticipantList,
        bool allowEditAfterSubmission,
        bool sendResponseCopyToParticipants)
    {
        GenerateParticipantList = generateParticipantList;
        AllowEditAfterSubmission = allowEditAfterSubmission;
        SendResponseCopyToParticipants = sendResponseCopyToParticipants;
    }

    public void AddQuestion(Question question)
    {
        _questions.Add(question);
    }

    public void RemoveQuestion(Question question)
    {
        _questions.Remove(question);
    }

    public void SetActive(bool isActive)
    {
        IsActive = isActive;
    }
}
