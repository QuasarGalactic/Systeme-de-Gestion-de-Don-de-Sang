
namespace SGDS.Server.Application.Common.Interfaces;

using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Prelevement.Entities;

public interface IApplicationDbContext
{
    // --- DOMAINE PRELEVEMENT ---
    DbSet<CroixRougeHaitienne> CroixRougeHaitienne { get; }
    DbSet<CentrePrelevement> CentrePrelevement { get; }

    // --- DOMAINE IDENTITÉ (PARTENAIRES & RÔLES) ---
    DbSet<Partenaire> Partenaire { get; }
    DbSet<Personne> Personne { get; }
    DbSet<Organisation> Organisation { get; }
    DbSet<Donneur> Donneur { get; }
    DbSet<Demandeur> Demandeur { get; }

    // --- DOMAINE DONATION ---
    DbSet<DonDeSang> DonDeSang { get; }
    DbSet<PocheSang> PocheSang { get; }
    DbSet<AnalyseMedicale> AnalyseMedicale { get; }
    DbSet<ProduitSanguin> ProduitSanguin { get; }

    /*
    DbSet<Demande> Demande { get; }
    DbSet<PlanificationRendezVous> PlanificationRendezVous { get; }
    DbSet<RendezVous> RendezVous { get; }
    */

    // Méthode générique pour le Repository Générique
    DbSet<TEntity> Set<TEntity>() where TEntity : class;

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}