using Domain.Entities;
using System.Linq.Expressions;

namespace Domain.Abstractions;

public interface IQuestionnaireRepository
{
    Task<IEnumerable<Questionnaire>> GetAsync(
        Expression<Func<Questionnaire, bool>>? filter = null,
        params Expression<Func<Questionnaire, object>>[] includes);
    
    Task<Questionnaire?> GetByIdAsync(Guid id);
    Task<Questionnaire?> GetByIdWithQuestionsAsync(Guid id);
    Task<List<Questionnaire>> GetByCompanyIdAsync(Guid companyId);
    Task<List<Questionnaire>> GetTemplatesAsync();
    Task AddAsync(Questionnaire questionnaire);
    void Update(Questionnaire questionnaire);
    void Delete(Questionnaire questionnaire);
    
    // Question operations
    Task<Question?> GetQuestionByIdAsync(Guid questionId);
    
    // Response operations
    Task<QuestionnaireResponse?> GetResponseByIdAsync(Guid responseId);
    Task<QuestionnaireResponse?> GetResponseByIdWithAnswersAsync(Guid responseId);
    Task<List<QuestionnaireResponse>> GetResponsesByQuestionnaireIdAsync(Guid questionnaireId);
    Task<List<QuestionnaireResponse>> GetResponsesByUserIdAsync(Guid userId);
    Task AddResponseAsync(QuestionnaireResponse response);
    void UpdateResponse(QuestionnaireResponse response);
}
