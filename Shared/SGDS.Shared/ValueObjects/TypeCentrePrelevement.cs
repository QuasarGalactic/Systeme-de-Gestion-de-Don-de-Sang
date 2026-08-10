
namespace SGDS.Shared.ValueObjects;

using System;
using System.Collections.Generic;
using System.Linq;

public sealed record TypeCentrePrelevement
{
    public static readonly TypeCentrePrelevement Fixe = new("FIXE");
    public static readonly TypeCentrePrelevement Mobile = new("MOBILE");

    // Liste statique des valeurs valides pour éviter la duplication de logique
    public static readonly IReadOnlyCollection<TypeCentrePrelevement> Tous = new[] { Fixe, Mobile };

    public string Valeur { get; init; } = string.Empty;

    // Constructeur privé sans paramètre requis par EF Core & la sérialisation JSON
    private TypeCentrePrelevement() { }

    private TypeCentrePrelevement(string valeur)
    {
        Valeur = valeur;
    }

    public static TypeCentrePrelevement Creer(string valeur)
    {
        if (string.IsNullOrWhiteSpace(valeur))
        {
            throw new ArgumentException("Le type de centre de prélèvement ne peut pas être vide.", nameof(valeur));
        }

        var valeurNormalisee = valeur.Trim().ToUpperInvariant();

        return valeurNormalisee switch
        {
            "FIXE" => Fixe,
            "MOBILE" => Mobile,
            _ => throw new ArgumentException($"Type de centre invalide : '{valeur}'. Valeurs acceptées : 'FIXE' ou 'MOBILE'.", nameof(valeur))
        };
    }

    public override string ToString() => Valeur;
}