using System.Text.Json;
using HrAiWorkflow.Agents.Models;
using Microsoft.Extensions.AI;

namespace HrAiWorkflow.Agents;

public class ComplianceAgent(IChatClient chatClient)
{
    private const string SystemPrompt =
        "You are an OPM compliance expert. Analyze job descriptions for federal hiring compliance. " +
        "Respond with a JSON object only — no markdown, no explanation. " +
        "Schema: { \"dutiesPresent\": bool, \"qualificationsPresent\": bool, " +
        "\"supervisoryStatusPresent\": bool, \"salaryBandPresent\": bool, \"issues\": [string] }";

    public async Task<ComplianceReport> ValidateAsync(
        string jdText,
        CancellationToken ct = default)
    {
        var messages = new List<ChatMessage>
        {
            new(ChatRole.System, SystemPrompt),
            new(ChatRole.User, $"Validate this job description:\n\n{jdText}")
        };

        var response = await chatClient.GetResponseAsync(messages, cancellationToken: ct);
        var json = response.Text ?? "{}";

        // Strip markdown code fences if the model wraps it
        json = json.Trim();
        if (json.StartsWith("```"))
        {
            var start = json.IndexOf('\n') + 1;
            var end = json.LastIndexOf("```");
            if (end > start) json = json[start..end].Trim();
        }

        try
        {
            var result = JsonSerializer.Deserialize<ComplianceReportDto>(json,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return new ComplianceReport
            {
                DutiesPresent = result?.DutiesPresent ?? false,
                QualificationsPresent = result?.QualificationsPresent ?? false,
                SupervisoryStatusPresent = result?.SupervisoryStatusPresent ?? false,
                SalaryBandPresent = result?.SalaryBandPresent ?? false,
                Issues = result?.Issues ?? []
            };
        }
        catch
        {
            return new ComplianceReport
            {
                Issues = ["Could not parse compliance report from LLM response."]
            };
        }
    }

    private sealed class ComplianceReportDto
    {
        public bool DutiesPresent { get; set; }
        public bool QualificationsPresent { get; set; }
        public bool SupervisoryStatusPresent { get; set; }
        public bool SalaryBandPresent { get; set; }
        public List<string> Issues { get; set; } = [];
    }
}
