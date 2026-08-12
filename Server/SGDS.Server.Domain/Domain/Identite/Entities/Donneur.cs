
namespace SGDS.Server.Domain.Identite.Entities;

using System;
using System.Collections.Generic;
using SGDS.Server.Domain.Common.Entities;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Shared.ValueObjects;

public class Donneur : BaseEntity
{
    public string CodeDonneur { get; private set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; private set; } = null!;
    public bool EstEligible { get; private set; } = true;
    public DateTime? DateDernierDon { get; private set; }

    // --- RELATION COMPOSITE / RÔLE VERS PARTENAIRE ---
    public Guid PartenaireId { get; private set; }
    public Partenaire Partenaire { get; private set; } = null!;

    // --- HISTORIQUE DES DONS DE SANG (1:N AU SINGULIER) ---
    private readonly List<DonDeSang> _historiqueDonDeSang = new();
    public IReadOnlyCollection<DonDeSang> HistoriqueDonDeSang => _historiqueDonDeSang.AsReadOnly();

    // Constructeur privé requis par EF Core
    protected Donneur() : base() { }

    /// <summary>
    /// Factory Method pour créer le rôle Donneur et l'associer à un Partenaire (Personne ou Organisation).
    /// </summary>
    public static Donneur Creer(
        Partenaire partenaire,
        string codeDonneur,
        GroupeSanguin groupeSanguin,
        string auteur)
    {
        ArgumentNullException.ThrowIfNull(partenaire, nameof(partenaire));
        ArgumentNullException.ThrowIfNull(groupeSanguin, nameof(groupeSanguin));
        ArgumentException.ThrowIfNullOrWhiteSpace(codeDonneur, nameof(codeDonneur));

        var donneur = new Donneur
        {
            PartenaireId = partenaire.Id,
            Partenaire = partenaire,
            CodeDonneur = codeDonneur.Trim().ToUpperInvariant(),
            GroupeSanguin = groupeSanguin,
            EstEligible = true
        };

        donneur.DefinirAuteurCreation(auteur);

        // Association réciproque avec l'agrégat Partenaire
        partenaire.AttribuerRoleDonneur(donneur, auteur);

        return donneur;
    }

    /// <summary>
    /// Surcharge pratique acceptant la chaîne directe (ex: "A+", "O-").
    /// </summary>
    public static Donneur Creer(
        Partenaire partenaire,
        string codeDonneur,
        string codeGroupeSanguin,
        string auteur)
    {
        var groupeSanguin = GroupeSanguin.FromCode(codeGroupeSanguin);
        return Creer(partenaire, codeDonneur, groupeSanguin, auteur);
    }

    /// <summary>
    /// Méthode métier : Effectuer un nouveau don de sang et l'ajouter à l'historique.
    /// </summary>
    public DonDeSang EffectuerDonDeSang(
        Guid centrePrelevementId,
        decimal quantitePreleveeMl,
        DateTime dateDon,
        string auteur)
    {
        if (!EstEligible)
        {
            throw new InvalidOperationException("Le donneur n'est pas éligible pour effectuer un don de sang.");
        }

        var don = DonDeSang.Creer(
            donneurId: Id,
            centrePrelevementId: centrePrelevementId,
            quantitePreleveeMl: quantitePreleveeMl,
            dateDon: dateDon,
            auteur: auteur
        );

        _historiqueDonDeSang.Add(don);
        EnregistrerNouveauDon(dateDon, auteur);

        return don;
    }

    /// <summary>
    /// Met à jour l'éligibilité du donneur (ex: suite à un examen médical).
    /// </summary>
    public void DefinirEligibilite(bool estEligible, string auteur)
    {
        EstEligible = estEligible;
        EnregistrerModification(auteur);
    }

    /// <summary>
    /// Enregistre la date du dernier don effectué par le donneur.
    /// </summary>
    public void EnregistrerNouveauDon(DateTime dateDon, string auteur)
    {
        if (dateDon > DateTime.UtcNow)
        {
            throw new ArgumentException("La date du don ne peut pas être dans le futur.", nameof(dateDon));
        }

        DateDernierDon = dateDon;
        EnregistrerModification(auteur);
    }

    /// <summary>
    /// Correction du groupe sanguin à partir d'une instance fortement typée (ex: erreur de saisie).
    /// </summary>
    public void MettreAJourGroupeSanguin(GroupeSanguin groupeSanguin, string auteur)
    {
        ArgumentNullException.ThrowIfNull(groupeSanguin, nameof(groupeSanguin));

        GroupeSanguin = groupeSanguin;
        EnregistrerModification(auteur);
    }

    /// <summary>
    /// Surcharge de mise à jour à partir du code chaîne (ex: "B+").
    /// </summary>
    public void MettreAJourGroupeSanguin(string codeGroupeSanguin, string auteur)
    {
        var groupeSanguin = GroupeSanguin.FromCode(codeGroupeSanguin);
        MettreAJourGroupeSanguin(groupeSanguin, auteur);
    }
}