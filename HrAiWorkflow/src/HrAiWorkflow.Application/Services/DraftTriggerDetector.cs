using System.Text.RegularExpressions;

namespace HrAiWorkflow.Application.Services;

public static class DraftTriggerDetector
{
    private static readonly string[] DraftKeywords =
    [
        "draft jd", "draft a jd", "write job description", "create jd",
        "write a job description", "draft job description", "create a job description",
        "generate jd", "generate job description", "draft the jd"
    ];

    public static bool IsDraftRequest(string message)
    {
        var lower = message.ToLowerInvariant();
        return DraftKeywords.Any(k => lower.Contains(k));
    }

    public static int? ExtractPositionId(string message)
    {
        // Match patterns like "position #42", "position 42", "id 42", "#42"
        var match = Regex.Match(message, @"(?:position\s*#?|#|id\s*)(\d+)", RegexOptions.IgnoreCase);
        if (match.Success && int.TryParse(match.Groups[1].Value, out var id))
            return id;
        return null;
    }
}
