/*
namespace SGDS.Server.Domain.Logistique.Entities;

using System;
using System.Collections.Generic;
using SGDS.Server.Domain.Common.Entities;
using SGDS.Shared.ValueObjects;

using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Logistique.Entities;
using SGDS.Server.Domain.Transfusion.Entities;


public sealed class PlanificationRendezVous : BaseEntity
{
    // =====================================
    // Relations
    // =====================================

    public Guid DonneurId { get; private set; }

    public Donneur Donneur { get; private set; } = null!;



    public Guid CentrePrelevementId { get; private set; }

    public CentrePrelevement CentrePrelevement { get; private set; } = null!;



    // =====================================
    // Rendez-vous associés
    // Planification 1 ---- * RendezVous
    // =====================================

    private readonly List<RendezVous> _rendezVous = new();


    public IReadOnlyCollection<RendezVous> RendezVousAssocies
        => _rendezVous.AsReadOnly();



    // =====================================
    // Informations planification
    // =====================================

    public DateTime DateHeurePlanifiee { get; private set; }


    public StatutRendezVous Statut { get; private set; }
        = StatutRendezVous.Planifie;



    // =====================================
    // EF Core
    // =====================================

    private PlanificationRendezVous()
    {
    }



    // =====================================
    // Constructeur métier
    // =====================================

    public PlanificationRendezVous(
        Guid donneurId,
        Guid centreTransfusionId,
        DateTime dateHeurePlanifiee)
    {
        if (donneurId == Guid.Empty)
            throw new ArgumentException(
                "Le donneur est obligatoire.",
                nameof(donneurId));


        if (centreTransfusionId == Guid.Empty)
            throw new ArgumentException(
                "Le centre de transfusion est obligatoire.",
                nameof(centreTransfusionId));


        if (dateHeurePlanifiee <= DateTime.UtcNow)
            throw new ArgumentException(
                "La date planifiée doit être dans le futur.",
                nameof(dateHeurePlanifiee));



        Id = Guid.CreateVersion7();

        DonneurId = donneurId;

        CentrePrelevementId = centreTransfusionId;

        DateHeurePlanifiee = dateHeurePlanifiee;

        Statut = StatutRendezVous.Planifie;
    }



    // =====================================
    // Factory
    // =====================================

    public static PlanificationRendezVous Creer(
        Guid donneurId,
        Guid centreTransfusionId,
        DateTime dateHeurePlanifiee)
    {
        return new PlanificationRendezVous(
            donneurId,
            centreTransfusionId,
            dateHeurePlanifiee);
    }



    // =====================================
    // Création d'un rendez-vous
    // =====================================

    public RendezVous CreerRendezVous()
    {
        if (Statut != StatutRendezVous.Planifie)
            throw new InvalidOperationException(
                "Impossible de créer un rendez-vous pour cette planification.");


        var rendezVous =
            SGDS.Server.Domain.Logistique.Entities.RendezVous
                .CreerPourPlanification(Id);



        _rendezVous.Add(rendezVous);


        EnregistrerModification("Système");


        return rendezVous;
    }



    // =====================================
    // Annulation pour retard
    // =====================================

    public void AnnulerPourRetard()
    {
        const int toleranceMinutes = 30;


        if (Statut != StatutRendezVous.Planifie)
            throw new InvalidOperationException(
                "Cette planification n'est plus active.");


        if (DateTime.UtcNow <= DateHeurePlanifiee.AddMinutes(toleranceMinutes))
            throw new InvalidOperationException(
                "Le délai de tolérance n'est pas dépassé.");



        Statut = StatutRendezVous.Annule;


        EnregistrerModification("Système");
    }



    // =====================================
    // Annulation volontaire
    // =====================================

    public void Annuler()
    {
        if (Statut == StatutRendezVous.Annule)
            return;


        Statut = StatutRendezVous.Annule;


        EnregistrerModification("Utilisateur");
    }



    // =====================================
    // Validation
    // =====================================

    public void MarquerCommeHonore()
    {
        if (Statut != StatutRendezVous.Planifie)
            throw new InvalidOperationException(
                "Seule une planification active peut être honorée.");


        Statut = StatutRendezVous.Honore;


        EnregistrerModification("Réception");
    }
}

*/