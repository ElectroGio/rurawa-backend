using Domain.Entities.Base;

namespace Domain.Entities;

public enum QuestionType
{
    ShortAnswer = 1,        // Respuesta corta
    LongAnswer = 2,         // Respuesta larga (párrafo)
    SingleChoice = 3,       // Opción múltiple (única respuesta)
    MultipleChoice = 4,     // Casillas de verificación (múltiples respuestas)
    Dropdown = 5,           // Lista desplegable
    LinearScale = 6,        // Escala lineal (1-5, 1-10, etc)
    Rating = 7,             // Calificación (estrellas)
    Date = 8,               // Fecha
    Time = 9,               // Hora
    FileUpload = 10         // Cargar archivo/imagen
}

public class Question : DomainObject
{
    public Guid QuestionnaireId { get; private set; }
    public virtual Questionnaire Questionnaire { get; private set; }
    
    public string QuestionText { get; private set; }
    public string? Description { get; private set; }
    public QuestionType Type { get; private set; }
    public int Order { get; private set; }
    public bool IsRequired { get; private set; }
    
    // For LinearScale type
    public int? MinScale { get; private set; }
    public int? MaxScale { get; private set; }
    public string? MinScaleLabel { get; private set; }
    public string? MaxScaleLabel { get; private set; }
    
    // For Rating type
    public int? MaxRating { get; private set; }
    
    // Points for grading
    public decimal? Points { get; private set; }
    
    private readonly List<QuestionOption> _options = new();
    public IReadOnlyCollection<QuestionOption> Options => _options.AsReadOnly();
    
    private readonly List<QuestionnaireAnswer> _answers = new();
    public IReadOnlyCollection<QuestionnaireAnswer> Answers => _answers.AsReadOnly();

    private Question()
    {
    }

    public Question(
        Guid questionnaireId,
        string questionText,
        QuestionType type,
        int order,
        bool isRequired = false,
        string? description = null,
        decimal? points = null)
    {
        QuestionnaireId = questionnaireId;
        QuestionText = questionText;
        Type = type;
        Order = order;
        IsRequired = isRequired;
        Description = description;
        Points = points;
    }

    public void UpdateQuestion(
        string questionText,
        string? description,
        bool isRequired,
        decimal? points)
    {
        QuestionText = questionText;
        Description = description;
        IsRequired = isRequired;
        Points = points;
    }

    public void UpdateOrder(int order)
    {
        Order = order;
    }

    public void ConfigureLinearScale(
        int minScale,
        int maxScale,
        string? minScaleLabel = null,
        string? maxScaleLabel = null)
    {
        if (Type != QuestionType.LinearScale)
            throw new InvalidOperationException("Linear scale configuration is only for LinearScale type questions");
            
        MinScale = minScale;
        MaxScale = maxScale;
        MinScaleLabel = minScaleLabel;
        MaxScaleLabel = maxScaleLabel;
    }

    public void ConfigureRating(int maxRating)
    {
        if (Type != QuestionType.Rating)
            throw new InvalidOperationException("Rating configuration is only for Rating type questions");
            
        MaxRating = maxRating;
    }

    public void AddOption(QuestionOption option)
    {
        if (Type != QuestionType.SingleChoice && 
            Type != QuestionType.MultipleChoice && 
            Type != QuestionType.Dropdown)
        {
            throw new InvalidOperationException("Options are only applicable for choice-based questions");
        }
        
        _options.Add(option);
    }

    public void RemoveOption(QuestionOption option)
    {
        _options.Remove(option);
    }

    public void ClearOptions()
    {
        _options.Clear();
    }
}
