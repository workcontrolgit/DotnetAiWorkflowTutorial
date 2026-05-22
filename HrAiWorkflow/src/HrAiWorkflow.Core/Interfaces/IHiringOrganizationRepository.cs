// src/HrAiWorkflow.Core/Interfaces/IHiringOrganizationRepository.cs
using HrAiWorkflow.Core.Entities;

namespace HrAiWorkflow.Core.Interfaces;

public interface IHiringOrganizationRepository
{
    Task<IEnumerable<HiringOrganization>> GetAllAsync(CancellationToken ct = default);
    Task<HiringOrganization?> GetByIdAsync(int id, CancellationToken ct = default);
}
