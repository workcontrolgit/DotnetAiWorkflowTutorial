using HrAiWorkflow.Application.Services;
using HrAiWorkflow.Agents.Models;
using Microsoft.Extensions.Logging;

namespace HrAiWorkflow.Agents;

public class AgentOrchestrator(
    HrDraftAgent draftAgent,
    ComplianceAgent complianceAgent,
    IDraftWorkflowService draftWorkflow,
    ILogger<AgentOrchestrator> logger)
{
    public async Task<(string JdText, ComplianceReport Report)> RunAsync(
        Guid draftId,
        int positionId,
        string managerPrompt,
        string? hrFeedback = null,
        CancellationToken ct = default)
    {
        logger.LogInformation("Orchestrator: running HrDraftAgent for draft {DraftId}", draftId);
        var jdText = await draftAgent.DraftAsync(positionId, managerPrompt, hrFeedback, ct);

        logger.LogInformation("Orchestrator: running ComplianceAgent for draft {DraftId}", draftId);
        var report = await complianceAgent.ValidateAsync(jdText, ct);

        logger.LogInformation("Orchestrator: submitting draft {DraftId} for review", draftId);
        await draftWorkflow.SubmitForReviewAsync(draftId, jdText, report.ToMarkdown());

        return (jdText, report);
    }
}
