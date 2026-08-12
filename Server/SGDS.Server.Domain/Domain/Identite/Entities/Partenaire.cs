
namespace SGDS.Server.Domain.Identite.Entities;

using System;
using System.Collections.Generic;
using SGDS.Server.Domain.Common.Entities;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.ValueObjects;

public class Partenaire : BaseEntity
{
    public TypePartenaire TypePartenaire { get; protected set; } = TypePartenaire.Personne!;
    public string Telephone { get; protected set; } = string.Empty;
    public string Email { get; protected set; } = string.Empty;
    public string Adresse { get; protected set; } = string.Empty;
    public bool EstActif { get; protected set; } = true;

    // --- RELATION N-à-N : Centres de transfusion associés ---
    private readonly List<CentrePrelevement> _centresTransfusion = new();
    public IReadOnlyCollection<CentrePrelevement> CentresTransfusion => _centresTransfusion.AsReadOnly();

    // --- COMPOSITION DES RÔLES (0..1) ---
    // Une Personne ou une Organisation peut cumuler les rôles Donneur et/ou Demandeur
    public Donneur? Donneur { get; protected set; }
    public Demandeur? Demandeur { get; protected set; }

    // Constructeur protégé requis par EF Core
    protected Partenaire() : base() { }

    // Constructeur d'instanciation de base
    public Partenaire(
        TypePartenaire typePartenaire,
        string telephone,
        string email,
        string adresse,
        string auteur) : base()
    {
        TypePartenaire = typePartenaire ?? throw new ArgumentNullException(nameof(typePartenaire));
        Telephone = telephone ?? string.Empty;
        Email = email ?? string.Empty;
        Adresse = adresse ?? string.Empty;
        EstActif = true;

        DefinirAuteurCreation(auteur);
    }

    // --- GESTION DU RÔLE DONNEUR ---

    public void AttribuerRoleDonneur(Donneur donneur, string auteur)
    {
        ArgumentNullException.ThrowIfNull(donneur);

        Donneur = donneur;
        EnregistrerModification(auteur);
    }

    public void RetirerRoleDonneur(string auteur)
    {
        if (Donneur is not null)
        {
            Donneur = null;
            EnregistrerModification(auteur);
        }
    }

    // --- GESTION DU RÔLE DEMANDEUR ---

    public void AttribuerRoleDemandeur(Demandeur demandeur, string auteur)
    {
        ArgumentNullException.ThrowIfNull(demandeur);

        Demandeur = demandeur;
        EnregistrerModification(auteur);
    }

    public void RetirerRoleDemandeur(string auteur)
    {
        if (Demandeur is not null)
        {
            Demandeur = null;
            EnregistrerModification(auteur);
        }
    }

    // --- GESTION DES CENTRES & STATUT ---

    public void AssocierCentre(CentrePrelevement centre, string auteur)
    {
        ArgumentNullException.ThrowIfNull(centre);

        if (!_centresTransfusion.Contains(centre))
        {
            _centresTransfusion.Add(centre);
            EnregistrerModification(auteur);
        }
    }

    public void DissocierCentre(CentrePrelevement centre, string auteur)
    {
        ArgumentNullException.ThrowIfNull(centre);

        if (_centresTransfusion.Remove(centre))
        {
            EnregistrerModification(auteur);
        }
    }

    public void DefinirStatutActif(bool estActif, string auteur)
    {
        EstActif = estActif;
        EnregistrerModification(auteur);
    }

    
}