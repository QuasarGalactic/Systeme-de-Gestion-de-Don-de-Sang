
namespace SGDS.Server.Infrastructure;

using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Infrastructure.Persistence;
using SGDS.Server.Infrastructure.Persistence.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // 1. Connection String & Entity Framework Core Context (PostgreSQL)
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("La chaîne de connexion 'DefaultConnection' est introuvable.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // 2. Abstraction du DbContext
        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // 3. Repository Générique Ouvert
        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));

        // 4. Repositories Spécifiques
        // --- Domaine Donation ---
        services.AddScoped<IDonDeSangRepository, DonDeSangRepository>();
        services.AddScoped<IPocheSangRepository, PocheSangRepository>();
        services.AddScoped<IAnalyseMedicaleRepository, AnalyseMedicaleRepository>();
        services.AddScoped<IProduitSanguinRepository, ProduitSanguinRepository>();

        // --- Domaine Transfusion ---
        services.AddScoped<ICroixRougeHaitienneRepository, CroixRougeHaitienneRepository>();
        services.AddScoped<ICentrePrelevementRepository, CentrePrelevementRepository>();

        // --- Domaine Identité ---
        services.AddScoped<IPartenaireRepository, PartenaireRepository>();
        services.AddScoped<IPersonneRepository, PersonneRepository>();
        services.AddScoped<IOrganisationRepository, OrganisationRepository>();
        services.AddScoped<IDonneurRepository, DonneurRepository>();
        services.AddScoped<IDemandeurRepository, DemandeurRepository>();

        // 5. Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}