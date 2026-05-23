using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using HrAiWorkflow.Application.Services;

namespace HrAiWorkflow.Web.Services;

public class WordExportService(IDraftWorkflowService draftWorkflow)
{
    public async Task<byte[]> ExportDraftAsync(Guid draftId)
    {
        var draft = await draftWorkflow.GetDraftAsync(draftId)
            ?? throw new InvalidOperationException($"Draft {draftId} not found.");

        var positionTitle = draft.Position?.Title ?? $"Position #{draft.PositionId}";
        var latestIteration = draft.Iterations
            .OrderByDescending(i => i.IterationNumber)
            .FirstOrDefault();
        var jdContent = latestIteration?.HrDraftOutput ?? draft.CurrentContent;
        var complianceReport = latestIteration?.ComplianceReport ?? string.Empty;

        using var ms = new MemoryStream();
        using (var doc = WordprocessingDocument.Create(ms, WordprocessingDocumentType.Document))
        {
            var mainPart = doc.AddMainDocumentPart();
            var body = new Body();

            // Title
            body.Append(new Paragraph(
                new ParagraphProperties(new ParagraphStyleId { Val = "Heading1" }),
                new Run(new Text($"{positionTitle} — Job Description Draft v{draft.IterationCount}"))));

            // Date + meta
            body.Append(new Paragraph(
                new Run(new Text($"Generated: {DateTimeOffset.UtcNow:yyyy-MM-dd HH:mm} UTC · Status: {draft.Status}"))));

            // Spacer
            body.Append(new Paragraph(new Run(new Text(""))));

            // JD content heading
            body.Append(new Paragraph(
                new ParagraphProperties(new ParagraphStyleId { Val = "Heading2" }),
                new Run(new Text("Job Description"))));

            // JD body
            foreach (var para in SplitToParagraphs(jdContent))
                body.Append(para);

            // Compliance section (if present)
            if (!string.IsNullOrEmpty(complianceReport))
            {
                body.Append(new Paragraph(
                    new ParagraphProperties(new ParagraphStyleId { Val = "Heading2" }),
                    new Run(new Text("OPM Compliance Report"))));

                foreach (var para in SplitToParagraphs(complianceReport))
                    body.Append(para);
            }

            mainPart.Document = new Document(body);
        }

        return ms.ToArray();
    }

    private static IEnumerable<Paragraph> SplitToParagraphs(string text) =>
        text.Split('\n')
            .Select(line => new Paragraph(new Run(new Text(line.TrimEnd('\r'))
            {
                Space = SpaceProcessingModeValues.Preserve
            })));
}
