using HrAiWorkflow.Core.Enums;

namespace HrAiWorkflow.Core.Entities;

public class DraftIteration
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DraftId { get; set; }
    public JobDescriptionDraft Draft { get; set; } = null!;
    public int IterationNumber { get; set; }
    public string HrDraftOutput { get; set; } = string.Empty;
    public string ComplianceReport { get; set; } = string.Empty;
    public string? HumanFeedback { get; set; }
    public RejectionRouting? RejectionRouting { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
