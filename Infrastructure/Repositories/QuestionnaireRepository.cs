using Domain.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Repositories;

internal sealed class QuestionnaireRepository : IQuestionnaireRepository
{
    private readonly ApplicationDbContext _context;

    public QuestionnaireRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Questionnaire>> GetAsync(
        Expression<Func<Questionnaire, bool>>? filter = null,
        params Expression<Func<Questionnaire, object>>[] includes)
    {
        IQueryable<Questionnaire> query = _context.Set<Questionnaire>();

        if (filter != null)
        {
            query = query.Where(filter);
        }

        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return await query.ToListAsync();
    }

    public async Task<Questionnaire?> GetByIdAsync(Guid id)
    {
        return await _context.Set<Questionnaire>()
            .Include(q => q.CreatedByUser)
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<Questionnaire?> GetByIdWithQuestionsAsync(Guid id)
    {
        return await _context.Set<Questionnaire>()
            .Include(q => q.CreatedByUser)
            .Include(q => q.Questions.OrderBy(qu => qu.Order))
                .ThenInclude(qu => qu.Options.OrderBy(o => o.Order))
            .FirstOrDefaultAsync(q => q.Id == id);
    }

    public async Task<List<Questionnaire>> GetByCompanyIdAsync(Guid companyId)
    {
        return await _context.Set<Questionnaire>()
            .Include(q => q.CreatedByUser)
            .Include(q => q.Questions)
            .Include(q => q.Responses)
            .Where(q => q.CompanyId == companyId && !q.IsTemplate)
            .OrderByDescending(q => q.Created)
            .ToListAsync();
    }

    public async Task<List<Questionnaire>> GetTemplatesAsync()
    {
        return await _context.Set<Questionnaire>()
            .Include(q => q.CreatedByUser)
            .Include(q => q.Questions)
            .Where(q => q.IsTemplate && q.IsActive)
            .OrderBy(q => q.Title)
            .ToListAsync();
    }

    public async Task AddAsync(Questionnaire questionnaire)
    {
        await _context.Set<Questionnaire>().AddAsync(questionnaire);
    }

    public void Update(Questionnaire questionnaire)
    {
        _context.Set<Questionnaire>().Update(questionnaire);
    }

    public void Delete(Questionnaire questionnaire)
    {
        _context.Set<Questionnaire>().Remove(questionnaire);
    }

    public async Task<Question?> GetQuestionByIdAsync(Guid questionId)
    {
        return await _context.Set<Question>()
            .Include(q => q.Options)
            .FirstOrDefaultAsync(q => q.Id == questionId);
    }

    public async Task<QuestionnaireResponse?> GetResponseByIdAsync(Guid responseId)
    {
        return await _context.Set<QuestionnaireResponse>()
            .Include(r => r.RespondentUser)
            .Include(r => r.Questionnaire)
            .FirstOrDefaultAsync(r => r.Id == responseId);
    }

    public async Task<QuestionnaireResponse?> GetResponseByIdWithAnswersAsync(Guid responseId)
    {
        return await _context.Set<QuestionnaireResponse>()
            .Include(r => r.RespondentUser)
            .Include(r => r.Questionnaire)
            .Include(r => r.Answers)
                .ThenInclude(a => a.Question)
            .Include(r => r.Answers)
                .ThenInclude(a => a.SelectedOption)
            .FirstOrDefaultAsync(r => r.Id == responseId);
    }

    public async Task<List<QuestionnaireResponse>> GetResponsesByQuestionnaireIdAsync(Guid questionnaireId)
    {
        return await _context.Set<QuestionnaireResponse>()
            .Include(r => r.RespondentUser)
            .Where(r => r.QuestionnaireId == questionnaireId)
            .OrderByDescending(r => r.Created)
            .ToListAsync();
    }

    public async Task<List<QuestionnaireResponse>> GetResponsesByUserIdAsync(Guid userId)
    {
        return await _context.Set<QuestionnaireResponse>()
            .Include(r => r.Questionnaire)
            .Where(r => r.RespondentUserId == userId)
            .OrderByDescending(r => r.Created)
            .ToListAsync();
    }

    public async Task AddResponseAsync(QuestionnaireResponse response)
    {
        await _context.Set<QuestionnaireResponse>().AddAsync(response);
    }

    public void UpdateResponse(QuestionnaireResponse response)
    {
        _context.Set<QuestionnaireResponse>().Update(response);
    }
}
