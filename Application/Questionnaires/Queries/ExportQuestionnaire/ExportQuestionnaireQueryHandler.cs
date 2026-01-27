using Application.Abstractions.Messaging;
using Application.Questionnaires.Services;

namespace Application.Questionnaires.Queries.ExportQuestionnaire;

internal sealed class ExportQuestionnaireQueryHandler 
    : IQueryHandler<ExportQuestionnaireQuery, byte[]>
{
    private readonly IQuestionnaireExportService _exportService;

    public ExportQuestionnaireQueryHandler(IQuestionnaireExportService exportService)
    {
        _exportService = exportService;
    }

    public async Task<byte[]> Handle(
        ExportQuestionnaireQuery request,
        CancellationToken cancellationToken)
    {
        return request.Format switch
        {
            ExportFormat.Excel => await _exportService.ExportToExcelAsync(request.QuestionnaireId),
            ExportFormat.Pdf => await _exportService.ExportToPdfAsync(request.QuestionnaireId),
            _ => throw new ArgumentException($"Unsupported export format: {request.Format}")
        };
    }
}
