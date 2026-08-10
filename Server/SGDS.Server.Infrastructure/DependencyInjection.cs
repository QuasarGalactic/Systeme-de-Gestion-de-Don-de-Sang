
namespace SGDS.Server.Infrastructure.Persistence;

using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Infrastructure.Persistence.Repositories;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistenceServices(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection") 
            ?? throw new InvalidOperationException("La chaîne de connexion 'DefaultConnection' est introuvable.");

        // =====================================
        // Database Context (PostgreSQL)
        // =====================================
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(connectionString, b => 
                b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName));
        });

        // =====================================
        // Application Layer Abstraction
        // =====================================
        services.AddScoped<IApplicationDbContext>(provider => 
            provider.GetRequiredService<ApplicationDbContext>());

        // =====================================
        // Generic Repository
        // =====================================
        services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));

        // =====================================
        // Specific Repositories
        // =====================================
        // --- Domaine Donation ---
        services.AddScoped<IDonDeSangRepository, DonDeSangRepository>();
        services.AddScoped<IPocheSangRepository, PocheSangRepository>();
        services.AddScoped<IAnalyseMedicaleRepository, AnalyseMedicaleRepository>();
        services.AddScoped<IProduitSanguinRepository, ProduitSanguinRepository>();

        // --- Domaine Transfusion ---
        services.AddScoped<ICroixRougeHaitienneRepository, CroixRougeHaitienneRepository>();
        services.AddScoped<ICentrePrelevementRepository, CentrePrelevementRepository>();

        // --- Domaine Identité (Partenaires & Rôles) ---
        services.AddScoped<IPartenaireRepository, PartenaireRepository>();
        services.AddScoped<IPersonneRepository, PersonneRepository>();
        services.AddScoped<IOrganisationRepository, OrganisationRepository>();
        services.AddScoped<IDonneurRepository, DonneurRepository>();
        services.AddScoped<IDemandeurRepository, DemandeurRepository>();

        // =====================================
        // Unit Of Work
        // =====================================
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // =====================================
        // Autres fonctionnalités (En attente)
        // =====================================
        /*
        services.AddScoped<IDemandeRepository, DemandeRepository>();
        services.AddScoped<IPlanificationRendezVousRepository, PlanificationRendezVousRepository>();
        services.AddScoped<IRendezVousRepository, RendezVousRepository>();
        */

        return services;
    }
}