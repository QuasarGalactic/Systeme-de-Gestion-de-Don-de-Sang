
namespace SGDS.Shared.ValueObjects;

using System;
using System.Collections.Generic;

public sealed record TypeAnalyse
{
    // Immuno-hématologie
    public static readonly TypeAnalyse GroupeRh = new("GROUPE_RH");
    public static readonly TypeAnalyse RAI = new("RAI");

    // Dépistage Sérologique & Infectieux
    public static readonly TypeAnalyse VIH = new("VIH");
    public static readonly TypeAnalyse HepatiteB = new("HEPATITE_B");
    public static readonly TypeAnalyse HepatiteC = new("HEPATITE_C");
    public static readonly TypeAnalyse Syphilis = new("SYPHILIS");
    public static readonly TypeAnalyse HTLV = new("HTLV");
    public static readonly TypeAnalyse Malaria = new("MALARIA");

    // Liste statique des valeurs valides
    public static readonly IReadOnlyCollection<TypeAnalyse> Tous = new[]
    {
        GroupeRh,
        RAI,
        VIH,
        HepatiteB,
        HepatiteC,
        Syphilis,
        HTLV,
        Malaria
    };

    public string Valeur { get; init; } = string.Empty;

    // Constructeur privé sans paramètre requis par EF Core & la sérialisation JSON
    private TypeAnalyse() { }

    private TypeAnalyse(string valeur)
    {
        Valeur = valeur;
    }

    public static TypeAnalyse Creer(string valeur)
    {
        if (string.IsNullOrWhiteSpace(valeur))
        {
            throw new ArgumentException("Le type d'analyse ne peut pas être vide.", nameof(valeur));
        }

        var valeurNormalisee = valeur.Trim().ToUpperInvariant();

        return valeurNormalisee switch
        {
            "GROUPE_RH" or "GROUPERH" or "GROUPE_RHESUS" => GroupeRh,
            "RAI" => RAI,
            "VIH" or "HIV" => VIH,
            "HEPATITE_B" or "HEPATITEB" or "HEPB" => HepatiteB,
            "HEPATITE_C" or "HEPATITEC" or "HEPC" => HepatiteC,
            "SYPHILIS" => Syphilis,
            "HTLV" => HTLV,
            "MALARIA" or "PALUDISME" => Malaria,
            _ => throw new ArgumentException(
                $"Type d'analyse invalide : '{valeur}'. Valeurs acceptées : 'GROUPE_RH', 'RAI', 'VIH', 'HEPATITE_B', 'HEPATITE_C', 'SYPHILIS', 'HTLV', 'MALARIA'.",
                nameof(valeur))
        };
    }

    public override string ToString() => Valeur;
}