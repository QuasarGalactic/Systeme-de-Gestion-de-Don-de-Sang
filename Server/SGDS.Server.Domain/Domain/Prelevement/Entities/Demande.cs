/*
namespace SGDS.Server.Domain.Transfusion.Entities;

using System;
using System.Collections.Generic;
using SGDS.Shared.ValueObjects;
using SGDS.Server.Domain.Common.Entities;
//using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Donation.Entities;
//using SGDS.Server.Domain.Logistique.Entities;

public sealed class Demande : BaseEntity
{
    public Guid DemandeurId { get; private set; }

    public Demandeur Demandeur { get; private set; } = null!;

    private readonly List<ProduitSanguinDemande> _produitSanguins = new();

    public IReadOnlyCollection<ProduitSanguinDemande> ProduitSanguins
        => _produitSanguins.AsReadOnly();

    public GroupeSanguin GroupeSanguin { get; private set; } = null!;

    public int Quantite { get; private set; }

    public bool EstUrgent { get; private set; }

    public StatutDemande Statut { get; private set; }
        = StatutDemande.EnAttente;

    public DateTime DateSoumission { get; private set; }

    private Demande()
    {
    }

    public Demande(
        Guid demandeurId,
        GroupeSanguin groupeSanguin,
        int quantite,
        bool estUrgent)
    {
        if (demandeurId == Guid.Empty)
            throw new ArgumentException(
                "Le demandeur est obligatoire.",
                nameof(demandeurId));

        if (groupeSanguin is null)
            throw new ArgumentNullException(
                nameof(groupeSanguin));

        if (quantite <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantite),
                "La quantité doit être supérieure à zéro.");

        Id = Guid.CreateVersion7();

        DemandeurId = demandeurId;
        GroupeSanguin = groupeSanguin;
        Quantite = quantite;
        EstUrgent = estUrgent;
        Statut = StatutDemande.EnAttente;
        DateSoumission = DateTime.UtcNow;
        DateCreation = DateTime.UtcNow; // Si BaseEntity utilise DateTime
    }

    public void Modifier(
        GroupeSanguin groupeSanguin,
        int quantite,
        bool estUrgent)
    {
        if (Statut != StatutDemande.EnAttente)
            throw new InvalidOperationException(
                "Une demande traitée ne peut plus être modifiée.");

        if (groupeSanguin is null)
            throw new ArgumentNullException(
                nameof(groupeSanguin));

        if (quantite <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(quantite),
                "La quantité doit être positive.");

        GroupeSanguin = groupeSanguin;
        Quantite = quantite;
        EstUrgent = estUrgent;

        EnregistrerModification("Utilisateur");
    }

    public void AjouterProduit(
        string typeProduit,
        int quantite,
        string notes = "")
    {
        if (Statut != StatutDemande.EnAttente)
            throw new InvalidOperationException(
                "La demande n'est plus modifiable.");

        var produit =
            new ProduitSanguinDemande(
                Id,
                typeProduit,
                quantite,
                notes);

        _produitSanguins.Add(produit);

        EnregistrerModification("Utilisateur");
    }

    public void ValiderSoumission()
    {
        if (Statut != StatutDemande.EnAttente)
            throw new InvalidOperationException(
                "Seule une demande en attente peut être validée.");

        Statut = StatutDemande.Validee;

        EnregistrerModification("Système");
    }

    public void AnnulerDemande()
    {
        if (Statut == StatutDemande.Annulee)
            return;

        Statut = StatutDemande.Annulee;

        EnregistrerModification("Système");
    }
}
*/