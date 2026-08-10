
namespace SGDS.Shared.ValueObjects;

using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

public record TypeProduitSanguin
{
    public string Value { get; init; }

    public static readonly TypeProduitSanguin GlobuleRouge = new("GLOBULE_ROUGE");
    public static readonly TypeProduitSanguin Plasma = new("PLASMA");
    public static readonly TypeProduitSanguin Plaquette = new("PLAQUETTE");

    private TypeProduitSanguin(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Le type de produit sanguin est obligatoire.", nameof(code));

        Value = code.Trim().ToUpperInvariant();
    }

    public static TypeProduitSanguin FromString(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le type de produit sanguin est obligatoire.", nameof(value));

        return value.Trim().ToUpperInvariant() switch
        {
            "GLOBULE_ROUGE" or "GLOBULE ROUGE" or "GR" => GlobuleRouge,
            "PLASMA" or "PL" => Plasma,
            "PLAQUETTE" or "PQ" => Plaquette,
            _ => throw new ArgumentException($"Type de produit sanguin invalide : {value}")
        };
    }

    // Rétrocompatibilité si le code existant utilise FromCode
    public static TypeProduitSanguin FromCode(string code) => FromString(code);

    public override string ToString() => Value;
}