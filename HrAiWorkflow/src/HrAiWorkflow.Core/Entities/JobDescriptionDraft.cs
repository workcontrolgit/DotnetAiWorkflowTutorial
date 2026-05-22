using HrAiWorkflow.Core.Enums;

namespace HrAiWorkflow.Core.Entities;

public class JobDescriptionDraft
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int PositionId { get; set; }
    public Position Position { get; set; } = null!;
    public DraftStatus Status { get; set; } = DraftStatus.Draft;
    public string CurrentContent { get; set; } = string.Empty;
    public int IterationCount { get; set; } = 0;
    public string CreatedByUserId { get; set; } = string.Empty;
    public string? AssignedSpecialistId { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;
    public ICollection<DraftIteration> Iterations { get; set; } = [];
    public ICollection<ApprovalRecord> ApprovalRecords { get; set; } = [];
}
