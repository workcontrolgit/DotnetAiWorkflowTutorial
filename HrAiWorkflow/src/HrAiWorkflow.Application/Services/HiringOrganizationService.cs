// src/HrAiWorkflow.Application/Services/HiringOrganizationService.cs
using HrAiWorkflow.Core.Entities;
using HrAiWorkflow.Core.Interfaces;

namespace HrAiWorkflow.Application.Services;

public class HiringOrganizationService(IHiringOrganizationRepository repo)
{
    public Task<IEnumerable<HiringOrganization>> GetAllOrganizationsAsync(CancellationToken ct = default)
        => repo.GetAllAsync(ct);

    public Task<HiringOrganization?> GetOrganizationByIdAsync(int id, CancellationToken ct = default)
        => repo.GetByIdAsync(id, ct);
}
