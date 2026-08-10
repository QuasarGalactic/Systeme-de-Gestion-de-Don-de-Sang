
namespace SGDS.Shared.ValueObjects;

using System;
using System.Text.Json.Serialization;

public sealed record TypePartenaire
{
    public static TypePartenaire Personne { get; } = new("PERSONNE");
    public static TypePartenaire Organisation { get; } = new("ORGANISATION");

    public string Valeur { get; init; } = string.Empty;

    // Constructeur sans paramètre public requis pour la désérialisation JSON par défaut et EF Core
    public TypePartenaire() { }

    [JsonConstructor]
    private TypePartenaire(string valeur)
    {
        Valeur = valeur;
    }

    public static TypePartenaire Creer(string valeur)
    {
        var valeurNormalisee = valeur?.Trim().ToUpper();
        return valeurNormalisee switch
        {
            "PERSONNE" => Personne,
            "ORGANISATION" => Organisation,
            _ => throw new ArgumentException($"Type de partenaire invalide : '{valeur}'. Valeurs acceptées : 'PERSONNE' ou 'ORGANISATION'.")
        };
    }

    public override string ToString() => Valeur;
}