namespace HrAiWorkflow.Agents.Models;

public class ComplianceReport
{
    public bool DutiesPresent { get; set; }
    public bool QualificationsPresent { get; set; }
    public bool SupervisoryStatusPresent { get; set; }
    public bool SalaryBandPresent { get; set; }
    public List<string> Issues { get; set; } = [];
    public bool IsCompliant => !Issues.Any();

    public string ToMarkdown()
    {
        var lines = new List<string>
        {
            "## OPM Compliance Report",
            $"- Duties: {(DutiesPresent ? "✔" : "✖")}",
            $"- Qualifications: {(QualificationsPresent ? "✔" : "✖")}",
            $"- Supervisory Status: {(SupervisoryStatusPresent ? "✔" : "✖")}",
            $"- Salary Band: {(SalaryBandPresent ? "✔" : "✖")}",
        };
        if (Issues.Any())
        {
            lines.Add("### Issues");
            lines.AddRange(Issues.Select(i => $"- {i}"));
        }
        return string.Join("\n", lines);
    }
}
