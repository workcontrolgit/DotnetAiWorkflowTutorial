// src/HrAiWorkflow.Infrastructure/Repositories/PositionRepository.cs
using HrAiWorkflow.Core.Entities;
using HrAiWorkflow.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HrAiWorkflow.Infrastructure.Repositories;

public class PositionRepository(HrDbContext db) : IPositionRepository
{
    private IQueryable<Position> BaseQuery =>
        db.Positions
          .Include(p => p.HiringOrganization)
          .Include(p => p.PositionRemuneration);

    public async Task<IEnumerable<Position>> GetAllAsync(CancellationToken ct = default)
        => await BaseQuery.ToListAsync(ct);

    public async Task<IEnumerable<Position>> GetOpenPositionsAsync(CancellationToken ct = default)
        => await BaseQuery.Where(p => p.IsOpen).ToListAsync(ct);

    public Task<Position?> GetByIdAsync(int id, CancellationToken ct = default)
        => BaseQuery.FirstOrDefaultAsync(p => p.Id == id, ct);

    public async Task<IEnumerable<Position>> GetByOrganizationAsync(int organizationId, CancellationToken ct = default)
        => await BaseQuery.Where(p => p.HiringOrganizationId == organizationId).ToListAsync(ct);
}
