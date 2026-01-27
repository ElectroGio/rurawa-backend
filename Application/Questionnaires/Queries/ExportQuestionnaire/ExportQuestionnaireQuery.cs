using Application.Abstractions.Messaging;

namespace Application.Questionnaires.Queries.ExportQuestionnaire;

public sealed record ExportQuestionnaireQuery(Guid QuestionnaireId, ExportFormat Format) 
    : IQuery<byte[]>;

public enum ExportFormat
{
    Excel,
    Pdf
}
