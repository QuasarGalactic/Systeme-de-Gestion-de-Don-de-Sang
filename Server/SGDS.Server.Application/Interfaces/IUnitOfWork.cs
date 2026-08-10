
namespace SGDS.Server.Application.Interfaces;

using System;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Application.Common.Interfaces;

public interface IUnitOfWork : IDisposable
{
    // --- DOMAINE DONATION ---
    IDonDeSangRepository DonDeSang { get; }
    IPocheSangRepository PocheSang { get; }
    IProduitSanguinRepository ProduitSanguin { get; }

    // --- DOMAINE TRANSFUSION ---
    ICroixRougeHaitienneRepository CroixRougeHaitienne { get; }
    ICentrePrelevementRepository CentrePrelevement { get; }

    // --- DOMAINE IDENTITÉ (PARTENAIRES & RÔLES) ---
    IPartenaireRepository Partenaire { get; }
    IPersonneRepository Personne { get; }
    IOrganisationRepository Organisation { get; }
    IDonneurRepository Donneur { get; }
    IDemandeurRepository Demandeur { get; }

    /*
    IDemandeRepository Demande { get; }
    IPlanificationRendezVousRepository PlanificationRendezVous { get; }
    IRendezVousRepository RendezVous { get; }
    */

    /// <summary>
    /// Accès dynamique à un dépôt générique pour n'importe quelle entité.
    /// </summary>
    IRepository<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : class;

    /// <summary>
    /// Valide l'ensemble des modifications dans une transaction atomique.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}