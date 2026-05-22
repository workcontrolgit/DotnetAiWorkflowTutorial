using HrAiWorkflow.Core.Enums;

namespace HrAiWorkflow.Core.Entities;

public class ApprovalRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid DraftId { get; set; }
    public JobDescriptionDraft Draft { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public ApprovalAction Action { get; set; }
    public string? Reason { get; set; }
    public DateTimeOffset Timestamp { get; set; } = DateTimeOffset.UtcNow;
}
