using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SistemaGestionTramites.Domain.Interfaces;
using SistemaGestionTramites.Infrastructure.Data;
using SistemaGestionTramites.Infrastructure.Services;
using SistemaGestionTramites.Infrastructure.Storage;

namespace SistemaGestionTramites.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        
        // DbContext configurado después del scaffold
        services.AddDbContext<SistemaGestionTramitesDbContext>(options =>
            options.UseSqlServer(connectionString));
        
        // AddHttpContextAccessor debe llamarse desde la API
        services.AddScoped<ICurrentUser, CurrentUserService>();
        services.AddScoped<IFileStorage, LocalFileStorage>();
        services.AddScoped<TicketCodeGenerator>();
        services.AddScoped<IWorkflowEngineService, WorkflowEngineService>();
        
        return services;
    }
}

