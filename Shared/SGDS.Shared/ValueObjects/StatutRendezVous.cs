
namespace SGDS.Shared.ValueObjects;

using System;
using System.Collections.Generic;
using System.Linq;


public sealed record StatutRendezVous
{
    // =====================================
    // Etat interne immutable
    // =====================================

    public string Value { get; private init; }



    // =====================================
    // Statuts métier
    // =====================================

    public static readonly StatutRendezVous Planifie =
        new("PLANIFIE");


    public static readonly StatutRendezVous Confirme =
        new("CONFIRME");


    public static readonly StatutRendezVous Annule =
        new("ANNULE");


    public static readonly StatutRendezVous Honore =
        new("HONORE");



    public static IReadOnlyCollection<StatutRendezVous> Liste =>
        new[]
        {
            Planifie,
            Confirme,
            Annule,
            Honore
        };



    // =====================================
    // Constructeur privé EF / Domaine
    // =====================================

    private StatutRendezVous(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Le statut est obligatoire.",
                nameof(value));

        Value = value.Trim().ToUpper();
    }



    // =====================================
    // Factory
    // =====================================

    public static StatutRendezVous Parse(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Le statut est obligatoire.",
                nameof(value));


        return Liste.FirstOrDefault(s =>
            s.Value.Equals(
                value.Trim(),
                StringComparison.OrdinalIgnoreCase))
            ??
            throw new ArgumentException(
                $"Statut rendez-vous inconnu : {value}",
                nameof(value));
    }



    // =====================================
    // Validation
    // =====================================

    public static bool TryParse(
        string value,
        out StatutRendezVous? result)
    {
        result = Liste.FirstOrDefault(s =>
            s.Value.Equals(
                value.Trim(),
                StringComparison.OrdinalIgnoreCase));


        return result != null;
    }



    // =====================================
    // Comparaison métier
    // =====================================

    public bool EstPlanifie()
        => this == Planifie;


    public bool EstConfirme()
        => this == Confirme;


    public bool EstAnnule()
        => this == Annule;


    public bool EstHonore()
        => this == Honore;



    public override string ToString()
        => Value;
}