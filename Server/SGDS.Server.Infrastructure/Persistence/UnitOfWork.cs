
namespace SGDS.Server.Infrastructure.Persistence;

using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using SGDS.Server.Application.Common.Interfaces;
using SGDS.Server.Application.Interfaces;
using SGDS.Server.Infrastructure.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly IApplicationDbContext _context;
    private readonly ConcurrentDictionary<string, object> _repositories = new();

    // --- DOMAINE DONATION ---
    public IDonDeSangRepository DonDeSang { get; }
    public IPocheSangRepository PocheSang { get; }
    public IAnalyseMedicaleRepository AnalyseMedicale { get; }
    public IProduitSanguinRepository ProduitSanguin { get; }

    // --- DOMAINE TRANSFUSION ---
    public ICroixRougeHaitienneRepository CroixRougeHaitienne { get; }
    public ICentrePrelevementRepository CentrePrelevement { get; }

    // --- DOMAINE IDENTITÉ ---
    public IPartenaireRepository Partenaire { get; }
    public IPersonneRepository Personne { get; }
    public IOrganisationRepository Organisation { get; }
    public IDonneurRepository Donneur { get; }
    public IDemandeurRepository Demandeur { get; }

    public UnitOfWork(
        IApplicationDbContext context,
        IDonDeSangRepository donDeSangRepository,
        IPocheSangRepository pocheSangRepository,
        IAnalyseMedicaleRepository analyseMedicaleRepository,
        IProduitSanguinRepository produitSanguinRepository,
        ICroixRougeHaitienneRepository croixRougeHaitienneRepository,
        ICentrePrelevementRepository centreTransfusionRepository,
        IPartenaireRepository partenaireRepository,
        IPersonneRepository personneRepository,
        IOrganisationRepository organisationRepository,
        IDonneurRepository donneurRepository,
        IDemandeurRepository demandeurRepository)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        
        // Donation
        DonDeSang = donDeSangRepository ?? throw new ArgumentNullException(nameof(donDeSangRepository));
        PocheSang = pocheSangRepository ?? throw new ArgumentNullException(nameof(pocheSangRepository));
        AnalyseMedicale = analyseMedicaleRepository ?? throw new ArgumentNullException(nameof(analyseMedicaleRepository));
        ProduitSanguin = produitSanguinRepository ?? throw new ArgumentNullException(nameof(produitSanguinRepository));

        // Transfusion
        CroixRougeHaitienne = croixRougeHaitienneRepository ?? throw new ArgumentNullException(nameof(croixRougeHaitienneRepository));
        CentrePrelevement = centreTransfusionRepository ?? throw new ArgumentNullException(nameof(centreTransfusionRepository));

        // Identité
        Partenaire = partenaireRepository ?? throw new ArgumentNullException(nameof(partenaireRepository));
        Personne = personneRepository ?? throw new ArgumentNullException(nameof(personneRepository));
        Organisation = organisationRepository ?? throw new ArgumentNullException(nameof(organisationRepository));
        Donneur = donneurRepository ?? throw new ArgumentNullException(nameof(donneurRepository));
        Demandeur = demandeurRepository ?? throw new ArgumentNullException(nameof(demandeurRepository));
    }

    /// <summary>
    /// Récupère ou instancie dynamiquement un dépôt générique pour n'importe quelle entité.
    /// </summary>
    public IRepository<TEntity, TKey> Repository<TEntity, TKey>() where TEntity : class
    {
        var typeName = typeof(TEntity).Name;

        return (IRepository<TEntity, TKey>)_repositories.GetOrAdd(typeName, _ =>
            new Repository<TEntity, TKey>(_context));
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public void Dispose()
    {
        if (_context is IDisposable disposableContext)
        {
            disposableContext.Dispose();
        }
        GC.SuppressFinalize(this);
    }
}