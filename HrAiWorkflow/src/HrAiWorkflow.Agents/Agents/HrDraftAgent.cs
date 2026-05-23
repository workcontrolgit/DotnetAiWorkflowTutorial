using Microsoft.Extensions.AI;

namespace HrAiWorkflow.Agents;

public class HrDraftAgent(IChatClient chatClient, IList<AITool> tools)
{
    private const string SystemPrompt =
        "You are an expert HR writer specializing in federal government job descriptions. " +
        "Write formal, clear job descriptions that comply with OPM standards. " +
        "Use the available tools to look up position details before writing.";

    public async Task<string> DraftAsync(
        int positionId,
        string managerPrompt,
        string? hrFeedback = null,
        CancellationToken ct = default)
    {
        var userMessage = $"Write a complete job description for position ID {positionId}. " +
                          $"Manager's request: {managerPrompt}";

        if (!string.IsNullOrWhiteSpace(hrFeedback))
            userMessage += $"\n\nPrevious draft was rejected. HR feedback: {hrFeedback}";

        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, SystemPrompt),
            new(ChatRole.User, userMessage)
        };

        var options = tools.Count > 0
            ? new ChatOptions { Tools = [.. tools] }
            : null;

        var response = await chatClient.GetResponseAsync(messages, options, ct);
        return response.Text ?? string.Empty;
    }
}
