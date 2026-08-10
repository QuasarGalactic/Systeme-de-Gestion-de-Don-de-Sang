
namespace SGDS.Server.Domain.Donation.Entities;

using System;
using SGDS.Server.Domain.Common.Entities;
using SGDS.Server.Domain.Identite.Entities;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.ValueObjects;

public class DonDeSang : BaseEntity
{
    public DateTime DateDon { get; private set; }
    public decimal QuantitePreleveeMl { get; private set; }
    public StatutDonDeSang Statut { get; private set; } = StatutDonDeSang.EnCours;

    // --- NAVIGATION VERS LE DONNEUR ---
    public Guid DonneurId { get; private set; }
    public Donneur Donneur { get; private set; } = null!;

    // --- NAVIGATION VERS LE CENTRE DE TRANSFUSION ---
    public Guid CentrePrelevementId { get; private set; }
    public CentrePrelevement CentrePrelevement { get; private set; } = null!;

    // --- RELATION 1:1 VERS POCHE DE SANG ---
    public PocheSang? PocheSang { get; private set; }

    // Constructeur privé requis par EF Core
    private DonDeSang() : base() { }

    /// <summary>
    /// Factory Method pour créer un DonDeSang.
    /// Initialise le statut à EN_COURS par défaut.
    /// </summary>
    public static DonDeSang Creer(
        Guid donneurId,
        Guid centrePrelevementId,
        decimal quantitePreleveeMl,
        DateTime dateDon,
        string auteur)
    {
        if (donneurId == Guid.Empty)
            throw new ArgumentException("Le don doit être associé à un donneur.", nameof(donneurId));

        if (centrePrelevementId == Guid.Empty)
            throw new ArgumentException("Le don doit être associé à un centre de prélevement.", nameof(centrePrelevementId));

        if (quantitePreleveeMl <= 0)
            throw new ArgumentException("La quantité prélevée doit être supérieure à zéro.", nameof(quantitePreleveeMl));

        if (dateDon > DateTime.UtcNow)
            throw new ArgumentException("La date du don ne peut pas être dans le futur.", nameof(dateDon));

        var don = new DonDeSang
        {
            DonneurId = donneurId,
            CentrePrelevementId = centrePrelevementId,
            QuantitePreleveeMl = quantitePreleveeMl,
            DateDon = dateDon,
            Statut = StatutDonDeSang.EnCours
        };

        don.DefinirAuteurCreation(auteur);
        return don;
    }

    /// <summary>
    /// Associe la poche de sang issue du don et valide le statut du don.
    /// </summary>
    public void AssocierPocheSang(PocheSang poche, string auteur)
    {
        ArgumentNullException.ThrowIfNull(poche, nameof(poche));

        PocheSang = poche;
        Statut = StatutDonDeSang.Valide;
        EnregistrerModification(auteur);
    }

    /// <summary>
    /// Change le statut du don (ex: REJETE en cas de test biologique non conforme).
    /// </summary>
    public void ChangerStatut(StatutDonDeSang nouveauStatut, string auteur)
    {
        ArgumentNullException.ThrowIfNull(nouveauStatut, nameof(nouveauStatut));

        Statut = nouveauStatut;
        EnregistrerModification(auteur);
    }

    /// <summary>
    /// Surcharge pour changer le statut à partir d'un code chaîne via FromValue.
    /// </summary>
    public void ChangerStatut(string codeStatut, string auteur)
    {
        var statut = StatutDonDeSang.FromValue(codeStatut);
        ChangerStatut(statut, auteur);
    }
}