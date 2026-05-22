// src/HrAiWorkflow.Core/Enums/SecurityClearance.cs
// USAJobs API: securityClearance
namespace HrAiWorkflow.Core.Enums;

public enum SecurityClearance
{
    NotRequired,
    PublicTrust,
    Confidential,
    Secret,
    TopSecret,
    TopSecretSCI    // TS/SCI
}
