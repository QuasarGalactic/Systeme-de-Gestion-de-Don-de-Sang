
namespace SGDS.Server.Infrastructure.Persistence;

using Microsoft.EntityFrameworkCore;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Prelevement.Entities;

public sealed class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) 
        : base(options)
    {
    }

    // --- DOMAINE PRELEVEMENT ---
    public DbSet<CroixRougeHaitienne> CroixRougeHaitienne => Set<CroixRougeHaitienne>();
    public DbSet<CentrePrelevement> CentrePrelevement => Set<CentrePrelevement>();

    // --- DOMAINE IDENTITÉ (PARTENAIRES & RÔLES) ---
    public DbSet<Partenaire> Partenaire => Set<Partenaire>();
    public DbSet<Personne> Personne => Set<Personne>();
    public DbSet<Organisation> Organisation => Set<Organisation>();
    public DbSet<Donneur> Donneur => Set<Donneur>();
    public DbSet<Demandeur> Demandeur => Set<Demandeur>();

    // --- DOMAINE DONATION ---
    public DbSet<DonDeSang> DonDeSang => Set<DonDeSang>();
    public DbSet<PocheSang> PocheSang => Set<PocheSang>();
    public DbSet<AnalyseMedicale> AnalyseMedicale => Set<AnalyseMedicale>();
    public DbSet<ProduitSanguin> ProduitSanguin => Set<ProduitSanguin>();

    // --- AUTRES DOMAINES (À DÉCOMMENTER AU FUR ET À MESURE) ---
    // public DbSet<Demande> Demande => Set<Demande>();
    // public DbSet<PlanificationRendezVous> PlanificationRendezVous => Set<PlanificationRendezVous>();
    // public DbSet<RendezVous> RendezVous => Set<RendezVous>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Détection et application automatique de toutes les Fluent Configurations (IEntityTypeConfiguration<T>)
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}