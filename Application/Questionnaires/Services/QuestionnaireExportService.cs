using Application.Questionnaires.DTOs;
using ClosedXML.Excel;
using System.IO;

namespace Application.Questionnaires.Services;

public interface IQuestionnaireExportService
{
    Task<byte[]> ExportToExcelAsync(Guid questionnaireId);
    Task<byte[]> ExportToPdfAsync(Guid questionnaireId);
}

public class QuestionnaireExportService : IQuestionnaireExportService
{
    private readonly Domain.Abstractions.IQuestionnaireRepository _repository;

    public QuestionnaireExportService(Domain.Abstractions.IQuestionnaireRepository repository)
    {
        _repository = repository;
    }

    public async Task<byte[]> ExportToExcelAsync(Guid questionnaireId)
    {
        var questionnaire = await _repository.GetByIdWithQuestionsAsync(questionnaireId);
        if (questionnaire == null)
        {
            throw new InvalidOperationException($"Questionnaire with ID '{questionnaireId}' not found.");
        }

        var responses = await _repository.GetResponsesByQuestionnaireIdAsync(questionnaireId);

        using var workbook = new XLWorkbook();
        var worksheet = workbook.Worksheets.Add("Respuestas");

        // Header row
        worksheet.Cell(1, 1).Value = "ID Respuesta";
        worksheet.Cell(1, 2).Value = "Participante";
        worksheet.Cell(1, 3).Value = "Fecha de Envío";
        worksheet.Cell(1, 4).Value = "Ubicación";

        int col = 5;
        foreach (var question in questionnaire.Questions.OrderBy(q => q.Order))
        {
            worksheet.Cell(1, col).Value = question.QuestionText;
            col++;
        }

        // Data rows
        int row = 2;
        foreach (var response in responses)
        {
            worksheet.Cell(row, 1).Value = response.Id.ToString();
            worksheet.Cell(row, 2).Value = $"{response.RespondentUser?.FirstName} {response.RespondentUser?.LastName}";
            worksheet.Cell(row, 3).Value = response.Created.ToString("dd/MM/yyyy HH:mm");
            worksheet.Cell(row, 4).Value = response.Location ?? "";

            col = 5;
            foreach (var question in questionnaire.Questions.OrderBy(q => q.Order))
            {
                var answer = response.Answers.FirstOrDefault(a => a.QuestionId == question.Id);
                string answerText = "";

                if (answer != null)
                {
                    if (!string.IsNullOrEmpty(answer.TextAnswer))
                    {
                        answerText = answer.TextAnswer;
                    }
                    else if (answer.NumericAnswer.HasValue)
                    {
                        answerText = answer.NumericAnswer.Value.ToString();
                    }
                    else if (answer.SelectedOptionId.HasValue)
                    {
                        var option = question.Options.FirstOrDefault(o => o.Id == answer.SelectedOptionId.Value);
                        answerText = option?.OptionText ?? "";
                    }
                }

                worksheet.Cell(row, col).Value = answerText;
                col++;
            }

            row++;
        }

        // Auto-fit columns
        worksheet.Columns().AdjustToContents();

        // Style header
        var headerRange = worksheet.Range(1, 1, 1, col - 1);
        headerRange.Style.Font.Bold = true;
        headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
        headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportToPdfAsync(Guid questionnaireId)
    {
        // TODO: Implement PDF export using a library like QuestPDF or iTextSharp
        throw new NotImplementedException("PDF export will be implemented with QuestPDF library");
    }
}
