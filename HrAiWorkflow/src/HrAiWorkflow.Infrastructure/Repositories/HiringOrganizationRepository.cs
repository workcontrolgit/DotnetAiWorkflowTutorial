// src/HrAiWorkflow.Infrastructure/Repositories/HiringOrganizationRepository.cs
using HrAiWorkflow.Core.Entities;
using HrAiWorkflow.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HrAiWorkflow.Infrastructure.Repositories;

public class HiringOrganizationRepository(HrDbContext db) : IHiringOrganizationRepository
{
    public async Task<IEnumerable<HiringOrganization>> GetAllAsync(CancellationToken ct = default)
        => await db.HiringOrganizations.Include(o => o.Positions).ToListAsync(ct);

    public Task<HiringOrganization?> GetByIdAsync(int id, CancellationToken ct = default)
        => db.HiringOrganizations.Include(o => o.Positions).FirstOrDefaultAsync(o => o.Id == id, ct);
}
