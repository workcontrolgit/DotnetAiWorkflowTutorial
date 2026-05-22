// src/HrAiWorkflow.Infrastructure/HrDbContext.cs
using HrAiWorkflow.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HrAiWorkflow.Infrastructure;

public class HrDbContext(DbContextOptions<HrDbContext> options) : DbContext(options)
{
    public DbSet<HiringOrganization>   HiringOrganizations   => Set<HiringOrganization>();
    public DbSet<Position>             Positions             => Set<Position>();
    public DbSet<PositionRemuneration> PositionRemunerations => Set<PositionRemuneration>();
    public DbSet<JobDescriptionDraft>  JobDescriptionDrafts  => Set<JobDescriptionDraft>();
    public DbSet<DraftIteration>       DraftIterations       => Set<DraftIteration>();
    public DbSet<ApprovalRecord>       ApprovalRecords       => Set<ApprovalRecord>();
    public DbSet<ChatSession>          ChatSessions          => Set<ChatSession>();
    public DbSet<ChatMessage>          ChatMessages          => Set<ChatMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PositionRemuneration>()
            .Property(r => r.MinimumRange).HasPrecision(18, 2);
        modelBuilder.Entity<PositionRemuneration>()
            .Property(r => r.MaximumRange).HasPrecision(18, 2);

        // 1-to-1: Position ↔ PositionRemuneration
        modelBuilder.Entity<PositionRemuneration>()
            .HasOne(r => r.Position)
            .WithOne(p => p.PositionRemuneration)
            .HasForeignKey<PositionRemuneration>(r => r.PositionId);
    }
}
