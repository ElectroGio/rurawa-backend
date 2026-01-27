using Domain.Entities.Base;

namespace Domain.Entities;

public class QuestionOption : DomainObject
{
    public Guid QuestionId { get; private set; }
    public virtual Question Question { get; private set; }
    
    public string OptionText { get; private set; }
    public int Order { get; private set; }
    public bool IsCorrect { get; private set; }  // For quizzes/graded questionnaires

    private QuestionOption()
    {
    }

    public QuestionOption(
        Guid questionId,
        string optionText,
        int order,
        bool isCorrect = false)
    {
        QuestionId = questionId;
        OptionText = optionText;
        Order = order;
        IsCorrect = isCorrect;
    }

    public void UpdateOption(string optionText, bool isCorrect)
    {
        OptionText = optionText;
        IsCorrect = isCorrect;
    }

    public void UpdateOrder(int order)
    {
        Order = order;
    }
}
