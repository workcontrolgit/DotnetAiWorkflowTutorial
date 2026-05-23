// src/HrAiWorkflow.Infrastructure/DependencyInjection.cs
using HrAiWorkflow.Application.Services;
using HrAiWorkflow.Core.Interfaces;
using HrAiWorkflow.Infrastructure.Repositories;
using HrAiWorkflow.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HrAiWorkflow.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<HrDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IPositionRepository, PositionRepository>();
        services.AddScoped<IHiringOrganizationRepository, HiringOrganizationRepository>();
        services.AddScoped<IChatHistoryService, ChatHistoryService>();
        services.AddScoped<IDraftWorkflowService, DraftWorkflowService>();

        return services;
    }
}
