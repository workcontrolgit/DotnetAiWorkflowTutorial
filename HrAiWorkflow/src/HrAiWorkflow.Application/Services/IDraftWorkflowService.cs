using HrAiWorkflow.Core.Entities;
using HrAiWorkflow.Core.Enums;

namespace HrAiWorkflow.Application.Services;

public interface IDraftWorkflowService
{
    Task<JobDescriptionDraft> CreateDraftAsync(int positionId, string managerId, string prompt);
    Task<DraftIteration> SubmitForReviewAsync(Guid draftId, string hrDraftOutput, string complianceReport);
    Task ApproveDraftAsync(Guid draftId, string specialistId);
    Task RejectDraftAsync(Guid draftId, string specialistId, string feedback, RejectionRouting routing);
    Task<JobDescriptionDraft?> GetDraftAsync(Guid draftId);
    Task<IReadOnlyList<JobDescriptionDraft>> GetPendingReviewsAsync();
}
