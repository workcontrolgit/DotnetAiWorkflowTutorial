// src/HrAiWorkflow.Infrastructure/HrDbContextFactory.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace HrAiWorkflow.Infrastructure;

public class HrDbContextFactory : IDesignTimeDbContextFactory<HrDbContext>
{
    public HrDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<HrDbContext>()
            .UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=HrAiWorkflow;Trusted_Connection=True;MultipleActiveResultSets=true")
            .Options;

        return new HrDbContext(options);
    }
}
