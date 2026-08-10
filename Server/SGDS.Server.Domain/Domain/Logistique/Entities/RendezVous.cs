/*
namespace SGDS.Server.Domain.Logistique.Entities;

using System;
using SGDS.Shared.ValueObjects;
using System.Collections.Generic;
using SGDS.Server.Domain.Common.Entities;


using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Donation.Entities;
using SGDS.Server.Domain.Transfusion.Entities;
using SGDS.Server.Domain.Logistique.Entities;


public sealed class RendezVous : BaseEntity
{
    // =====================================
    // Relation PlanificationRendezVous
    // Planification 1 ---- 0..1 RendezVous
    // =====================================

    public Guid PlanificationRendezVousId { get; private set; }

    public PlanificationRendezVous PlanificationRendezVous { get; private set; } = null!;



    // =====================================
    // Informations rendez-vous
    // =====================================

    public string CodeTicket { get; private set; } = null!;


    public DateTime? DateHeurePresentation { get; private set; }



    public StatutRendezVous Statut { get; private set; }
        = StatutRendezVous.Planifie;



    // =====================================
    // EF Core
    // =====================================

    private RendezVous()
    {
    }



    // =====================================
    // Constructeur métier
    // =====================================

    public RendezVous(
        Guid planificationRendezVousId,
        string codeTicket)
    {
        if (planificationRendezVousId == Guid.Empty)
            throw new ArgumentException(
                "La planification du rendez-vous est obligatoire.",
                nameof(planificationRendezVousId));


        if (string.IsNullOrWhiteSpace(codeTicket))
            throw new ArgumentException(
                "Le code ticket est obligatoire.",
                nameof(codeTicket));


        Id = Guid.CreateVersion7();


        PlanificationRendezVousId = planificationRendezVousId;


        CodeTicket = codeTicket
            .Trim()
            .ToUpperInvariant();


        Statut = StatutRendezVous.Planifie;
    }



    // =====================================
    // Factory
    // =====================================

    public static RendezVous CreerPourPlanification(
        Guid planificationRendezVousId)
    {
        var ticket =
            $"RDV-{DateTime.UtcNow:yyyyMMdd}-{Guid.CreateVersion7()
                .ToString()[..4]
                .ToUpperInvariant()}";


        return new RendezVous(
            planificationRendezVousId,
            ticket);
    }



    // =====================================
    // Cycle de vie
    // =====================================

    public void ValiderPresence()
    {
        if (Statut != StatutRendezVous.Planifie)
            throw new InvalidOperationException(
                "Seul un rendez-vous planifié peut être confirmé.");


        Statut = StatutRendezVous.Confirme;

        DateHeurePresentation = DateTime.UtcNow;


        EnregistrerModification("Réception");
    }



    public void MarquerAbsence()
    {
        if (Statut != StatutRendezVous.Planifie)
            throw new InvalidOperationException(
                "Ce rendez-vous ne peut plus être annulé.");


        Statut = StatutRendezVous.Annule;


        EnregistrerModification("Réception");
    }
}

*/