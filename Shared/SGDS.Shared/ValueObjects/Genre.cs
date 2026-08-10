
namespace SGDS.Shared.ValueObjects;

using System;
using System.Text.Json.Serialization;

public record Genre
{
    public string Value { get; init; } = string.Empty;

    public static readonly Genre Masculin = new("M");
    public static readonly Genre Feminin = new("F");

    // 1. Constructeur sans paramètre public (requis pour la désérialisation JSON par défaut & EF Core)
    public Genre() { }

    // 2. Attribut [JsonConstructor] pour binder la propriété "Value" (ou "value") lors de la désérialisation
    [JsonConstructor]
    private Genre(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le genre est obligatoire.", nameof(value));

        Value = value.Trim().ToUpperInvariant();
    }

    public static Genre FromString(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le genre est obligatoire.", nameof(value));

        return value.Trim().ToUpperInvariant() switch
        {
            "M" or "MASCULIN" => Masculin,
            "F" or "FEMININ" => Feminin,
            _ => throw new ArgumentException($"Genre invalide : '{value}'. Valeurs acceptées : 'M', 'F', 'MASCULIN' ou 'FEMININ'.")
        };
    }

    // Rétrocompatibilité si votre code existant utilise FromCode
    public static Genre FromCode(string code) => FromString(code);

    public override string ToString() => Value;
}