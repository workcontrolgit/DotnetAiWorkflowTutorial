using HrAiWorkflow.Application.Services;
using HrAiWorkflow.Core.Entities;
using HrAiWorkflow.Core.Enums;
using Microsoft.EntityFrameworkCore;

namespace HrAiWorkflow.Infrastructure.Services;

public class DraftWorkflowService(HrDbContext db) : IDraftWorkflowService
{
    public async Task<JobDescriptionDraft> CreateDraftAsync(int positionId, string managerId, string prompt)
    {
        var draft = new JobDescriptionDraft
        {
            PositionId = positionId,
            CreatedByUserId = managerId,
            Status = DraftStatus.Draft,
            CurrentContent = prompt
        };
        db.JobDescriptionDrafts.Add(draft);
        await db.SaveChangesAsync();
        return draft;
    }

    public async Task<DraftIteration> SubmitForReviewAsync(Guid draftId, string hrDraftOutput, string complianceReport)
    {
        var draft = await db.JobDescriptionDrafts
            .Include(d => d.Iterations)
            .FirstOrDefaultAsync(d => d.Id == draftId)
            ?? throw new InvalidOperationException($"Draft {draftId} not found.");

        draft.IterationCount++;
        draft.Status = DraftStatus.UnderReview;
        draft.CurrentContent = hrDraftOutput;
        draft.UpdatedAt = DateTimeOffset.UtcNow;

        var iteration = new DraftIteration
        {
            DraftId = draftId,
            IterationNumber = draft.IterationCount,
            HrDraftOutput = hrDraftOutput,
            ComplianceReport = complianceReport
        };
        db.DraftIterations.Add(iteration);
        await db.SaveChangesAsync();
        return iteration;
    }

    public async Task ApproveDraftAsync(Guid draftId, string specialistId)
    {
        var draft = await db.JobDescriptionDrafts
            .Include(d => d.Position)
            .FirstOrDefaultAsync(d => d.Id == draftId)
            ?? throw new InvalidOperationException($"Draft {draftId} not found.");

        draft.Status = DraftStatus.Final;
        draft.UpdatedAt = DateTimeOffset.UtcNow;

        if (draft.Position is not null)
            draft.Position.JobDescriptionFinal = draft.CurrentContent;

        db.ApprovalRecords.Add(new ApprovalRecord
        {
            DraftId = draftId,
            UserId = specialistId,
            Action = ApprovalAction.Approved
        });

        await db.SaveChangesAsync();
    }

    public async Task RejectDraftAsync(Guid draftId, string specialistId, string feedback, RejectionRouting routing)
    {
        var draft = await db.JobDescriptionDrafts.FindAsync(draftId)
            ?? throw new InvalidOperationException($"Draft {draftId} not found.");

        draft.Status = DraftStatus.Rejected;
        draft.UpdatedAt = DateTimeOffset.UtcNow;

        db.ApprovalRecords.Add(new ApprovalRecord
        {
            DraftId = draftId,
            UserId = specialistId,
            Action = ApprovalAction.Rejected,
            Reason = feedback
        });

        await db.SaveChangesAsync();
    }

    public async Task<JobDescriptionDraft?> GetDraftAsync(Guid draftId) =>
        await db.JobDescriptionDrafts
            .Include(d => d.Iterations)
            .Include(d => d.ApprovalRecords)
            .Include(d => d.Position)
            .FirstOrDefaultAsync(d => d.Id == draftId);

    public async Task<IReadOnlyList<JobDescriptionDraft>> GetPendingReviewsAsync() =>
        await db.JobDescriptionDrafts
            .Include(d => d.Position)
            .Where(d => d.Status == DraftStatus.UnderReview)
            .OrderByDescending(d => d.UpdatedAt)
            .ToListAsync();
}
