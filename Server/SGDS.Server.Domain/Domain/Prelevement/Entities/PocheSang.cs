
namespace SGDS.Server.Domain.Prelevement.Entities;

using System;
using System.Collections.Generic;
using SGDS.Server.Domain.Common.Entities;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Shared.ValueObjects;

public class PocheSang : BaseEntity
{
    public string NumeroPoche { get; private set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; private set; } = null!;
    public StatutPoche Statut { get; private set; } = StatutPoche.EnStock;

    // --- RELATION 1:1 AVEC DON DE SANG ---
    public Guid DonDeSangId { get; private set; }
    public DonDeSang DonDeSang { get; private set; } = null!;

    // --- RELATION EN COMPOSITION (1:N) VERS PRODUIT SANGUIN ---
    private readonly List<ProduitSanguin> _produitsSanguins = new();
    public IReadOnlyCollection<ProduitSanguin> ProduitsSanguins => _produitsSanguins.AsReadOnly();

    // --- RELATION EN COMPOSITION (1:N) VERS ANALYSE MEDICALE ---
    private readonly List<AnalyseMedicale> _analysesMedicales = new();
    public IReadOnlyCollection<AnalyseMedicale> AnalysesMedicales => _analysesMedicales.AsReadOnly();

    // Constructeur privé requis par EF Core
    private PocheSang() : base() { }

    /// <summary>
    /// Factory Method pour créer une PocheSang.
    /// Génère automatiquement en composition ses 3 produits sanguins dérivés.
    /// </summary>
    public static PocheSang Creer(
        Guid donDeSangId,
        string numeroPoche,
        GroupeSanguin groupeSanguin,
        string auteur)
    {
        if (donDeSangId == Guid.Empty)
            throw new ArgumentException("La poche de sang doit être associée à un don de sang.", nameof(donDeSangId));

        ArgumentException.ThrowIfNullOrWhiteSpace(numeroPoche, nameof(numeroPoche));
        ArgumentNullException.ThrowIfNull(groupeSanguin, nameof(groupeSanguin));

        var poche = new PocheSang
        {
            DonDeSangId = donDeSangId,
            NumeroPoche = numeroPoche.Trim().ToUpperInvariant(),
            GroupeSanguin = groupeSanguin,
            Statut = StatutPoche.EnStock
        };

        poche.DefinirAuteurCreation(auteur);
        poche.GenererProduitsSanguins(auteur);

        return poche;
    }

    /// <summary>
    /// Surcharge acceptant le code chaîne du groupe sanguin (ex: "A+", "O-").
    /// </summary>
    public static PocheSang Creer(
        Guid donDeSangId,
        string numeroPoche,
        string codeGroupeSanguin,
        string auteur)
    {
        var groupeSanguin = GroupeSanguin.FromCode(codeGroupeSanguin);
        return Creer(donDeSangId, numeroPoche, groupeSanguin, auteur);
    }

    /// <summary>
    /// Modifie le statut du cycle de vie de la poche.
    /// </summary>
    public void ChangerStatut(StatutPoche nouveauStatut, string auteur)
    {
        ArgumentNullException.ThrowIfNull(nouveauStatut, nameof(nouveauStatut));

        Statut = nouveauStatut;
        EnregistrerModification(auteur);
    }

    /// <summary>
    /// Fractionne la poche en ses 3 produits dérivés (GLOBULE_ROUGE, PLASMA, PLAQUETTE)
    /// en calculant la durée de conservation selon les normes médicales.
    /// </summary>
    private void GenererProduitsSanguins(string auteur)
    {
        var maintenant = DateTime.UtcNow;

        var configurations = new (TypeProduitSanguin Type, int DureeJours)[]
        {
            (TypeProduitSanguin.GlobuleRouge, 42),
            (TypeProduitSanguin.Plasma,       365),
            (TypeProduitSanguin.Plaquette,    7)
        };

        foreach (var (type, dureeJours) in configurations)
        {
            var codeProduit = $"{NumeroPoche}-{type.Value}";
            var dateExpiration = maintenant.AddDays(dureeJours);

            var produit = ProduitSanguin.Creer(
                pocheSangId: Id,
                codeProduit: codeProduit,
                typeProduit: type,
                groupeSanguin: GroupeSanguin,
                datePreparation: maintenant,
                dateExpiration: dateExpiration,
                auteur: auteur
            );

            _produitsSanguins.Add(produit);
        }
    }
}