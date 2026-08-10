
namespace SGDS.Server.Domain.Identite.Entities;

using System;
using System.Collections.Generic;
using SGDS.Server.Domain.Common.Entities;

public class Demandeur : BaseEntity
{
    public string CodeDemandeur { get; private set; } = string.Empty;
    public string RaisonDemande { get; private set; } = string.Empty;
    public bool EstPrioritaire { get; private set; } = false;

    // --- RELATION COMPOSITE / RÔLE VERS PARTENAIRE ---
    public Guid PartenaireId { get; private set; }
    public Partenaire Partenaire { get; private set; } = null!;

    // --- NAVIGATION VERS LES DEMANDES DE SANG ---
    // private readonly List<Demande> _demandes = new();
    // public IReadOnlyCollection<Demande> Demandes => _demandes.AsReadOnly();

    // Constructeur privé requis par EF Core
    private Demandeur() : base() { }

    /// <summary>
    /// Factory Method pour créer le rôle Demandeur et l'associer à un Partenaire (Personne ou Organisation).
    /// </summary>
    public static Demandeur Creer(
        Partenaire partenaire,
        string codeDemandeur,
        string raisonDemande,
        bool estPrioritaire,
        string auteur)
    {
        ArgumentNullException.ThrowIfNull(partenaire, nameof(partenaire));
        ArgumentException.ThrowIfNullOrWhiteSpace(codeDemandeur, nameof(codeDemandeur));

        var demandeur = new Demandeur
        {
            PartenaireId = partenaire.Id,
            Partenaire = partenaire,
            CodeDemandeur = codeDemandeur.Trim().ToUpperInvariant(),
            RaisonDemande = raisonDemande?.Trim() ?? string.Empty,
            EstPrioritaire = estPrioritaire
        };

        demandeur.DefinirAuteurCreation(auteur);

        // Association réciproque avec l'agrégat Partenaire
        partenaire.AttribuerRoleDemandeur(demandeur, auteur);

        return demandeur;
    }

    /// <summary>
    /// Surcharge pratique sans le paramètre raisonDemande si optionnel à la création.
    /// </summary>
    public static Demandeur Creer(
        Partenaire partenaire,
        string codeDemandeur,
        string auteur)
    {
        return Creer(partenaire, codeDemandeur, string.Empty, false, auteur);
    }

    /// <summary>
    /// Définit si le demandeur a une priorité d'attribution (ex: urgence vitale, hôpital partenaire).
    /// </summary>
    public void DefinirPriorite(bool estPrioritaire, string auteur)
    {
        EstPrioritaire = estPrioritaire;
        EnregistrerModification(auteur);
    }

    /// <summary>
    /// Met à jour le motif ou la raison récurrente de demande.
    /// </summary>
    public void MettreAJourRaisonDemande(string raisonDemande, string auteur)
    {
        RaisonDemande = raisonDemande?.Trim() ?? string.Empty;
        EnregistrerModification(auteur);
    }
}