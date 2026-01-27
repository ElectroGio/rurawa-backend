using Application.Questionnaires.Commands.CreateQuestionnaire;
using Application.Questionnaires.Commands.UpdateQuestionnaire;
using Application.Questionnaires.Commands.DeleteQuestionnaire;
using Application.Questionnaires.Commands.SubmitQuestionnaireResponse;
using Application.Questionnaires.DTOs;
using Application.Questionnaires.Queries.GetAllQuestionnaires;
using Application.Questionnaires.Queries.GetQuestionnaireById;
using Application.Questionnaires.Queries.GetQuestionnaireResponses;
using Application.Questionnaires.Queries.GetTemplates;
using Application.Questionnaires.Queries.ExportQuestionnaire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Presentation.Controllers;

/// <summary>
/// Represents the questionnaire controller.
/// </summary>
[Authorize]
public sealed class QuestionnairesController : ApiController
{
    /// <summary>
    /// Retrieves a list of questionnaires associated with the specified company.
    /// </summary>
    /// <param name="companyId">The identifier of the company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of questionnaires.</returns>
    [HttpGet]
    [ProducesResponseType(typeof(List<QuestionnaireResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetQuestionnairesAsync(
        [FromQuery] Guid companyId,
        CancellationToken cancellationToken)
    {
        var query = new GetAllQuestionnairesQuery(companyId);
        var questionnaires = await Sender.Send(query, cancellationToken);
        return Ok(questionnaires);
    }

    /// <summary>
    /// Retrieves all available questionnaire templates.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of template questionnaires.</returns>
    [HttpGet("templates")]
    [ProducesResponseType(typeof(List<QuestionnaireResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTemplatesAsync(
        CancellationToken cancellationToken)
    {
        var query = new GetTemplatesQuery();
        var templates = await Sender.Send(query, cancellationToken);
        return Ok(templates);
    }

    /// <summary>
    /// Retrieves a questionnaire by its identifier with all questions and options.
    /// </summary>
    /// <param name="id">The questionnaire identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The questionnaire details.</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(QuestionnaireDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQuestionnaireByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetQuestionnaireByIdQuery(id);
        var questionnaire = await Sender.Send(query, cancellationToken);
        return Ok(questionnaire);
    }

    /// <summary>
    /// Creates a new questionnaire.
    /// </summary>
    /// <param name="request">The create questionnaire request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the newly created questionnaire.</returns>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateQuestionnaireAsync(
        [FromBody] CreateQuestionnaireRequest request,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var companyId = Guid.Parse(User.FindFirstValue("CompanyId")!);
        
        var command = new CreateQuestionnaireCommand(request, companyId, userId);
        var questionnaireId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetQuestionnaireByIdAsync), new { id = questionnaireId }, questionnaireId);
    }

    /// <summary>
    /// Updates an existing questionnaire.
    /// </summary>
    /// <param name="id">The questionnaire identifier.</param>
    /// <param name="request">The update questionnaire request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpPut("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateQuestionnaireAsync(
        Guid id,
        [FromBody] UpdateQuestionnaireRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateQuestionnaireCommand(id, request);
        await Sender.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Deletes a questionnaire.
    /// </summary>
    /// <param name="id">The questionnaire identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteQuestionnaireAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new DeleteQuestionnaireCommand(id);
        await Sender.Send(command, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Retrieves all responses for a questionnaire.
    /// </summary>
    /// <param name="id">The questionnaire identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of responses.</returns>
    [HttpGet("{id}/responses")]
    [ProducesResponseType(typeof(List<ResponseSummaryResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQuestionnaireResponsesAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var query = new GetQuestionnaireResponsesQuery(id);
        var responses = await Sender.Send(query, cancellationToken);
        return Ok(responses);
    }

    /// <summary>
    /// Submits a response to a questionnaire.
    /// </summary>
    /// <param name="id">The questionnaire identifier.</param>
    /// <param name="request">The submit response request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the response.</returns>
    [HttpPost("{id}/responses")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitResponseAsync(
        Guid id,
        [FromBody] SubmitQuestionnaireResponseRequest request,
        CancellationToken cancellationToken)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        
        var command = new SubmitQuestionnaireResponseCommand(id, request, userId);
        var responseId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(SubmitResponseAsync), new { id = responseId }, responseId);
    }

    /// <summary>
    /// Exports questionnaire responses to Excel or PDF.
    /// </summary>
    /// <param name="id">The questionnaire identifier.</param>
    /// <param name="format">The export format (excel or pdf).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exported file.</returns>
    [HttpGet("{id}/export")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportAsync(
        Guid id,
        [FromQuery] string format = "excel",
        CancellationToken cancellationToken = default)
    {
        var exportFormat = format.ToLower() switch
        {
            "excel" => ExportFormat.Excel,
            "pdf" => ExportFormat.Pdf,
            _ => ExportFormat.Excel
        };

        var query = new ExportQuestionnaireQuery(id, exportFormat);
        var fileBytes = await Sender.Send(query, cancellationToken);

        var contentType = exportFormat == ExportFormat.Excel
            ? "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
            : "application/pdf";

        var fileName = exportFormat == ExportFormat.Excel
            ? $"cuestionario_{id}_{DateTime.Now:yyyyMMdd}.xlsx"
            : $"cuestionario_{id}_{DateTime.Now:yyyyMMdd}.pdf";

        return File(fileBytes, contentType, fileName);
    }
}
