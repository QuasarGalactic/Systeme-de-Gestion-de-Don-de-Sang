
namespace SGDS.Shared.ValueObjects;

using System;
using System.Collections.Generic;
using System.Linq;

public sealed record StatutProduitSanguin
{
    public string Value { get; init; }

    private StatutProduitSanguin(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le statut du produit sanguin est obligatoire.", nameof(value));

        Value = value.Trim();
    }

    public static readonly StatutProduitSanguin Disponible = new("DISPONIBLE");
    public static readonly StatutProduitSanguin Reserve = new("RESERVE");
    public static readonly StatutProduitSanguin Transfuse = new("TRANSFUSE");
    public static readonly StatutProduitSanguin Perime = new("PERIME");
    public static readonly StatutProduitSanguin Detruit = new("DETRUIT");

    public static readonly IReadOnlyList<StatutProduitSanguin> Liste = new List<StatutProduitSanguin>
    {
        Disponible,
        Reserve,
        Transfuse,
        Perime,
        Detruit
    }.AsReadOnly();

    public static StatutProduitSanguin FromValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le statut du produit sanguin est obligatoire.", nameof(value));

        return Liste.FirstOrDefault(
            statut => statut.Value.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Statut produit sanguin invalide : {value}");
    }

    public static StatutProduitSanguin FromString(string value) => FromValue(value);

    public static StatutProduitSanguin Parse(string value)
    {
        return FromValue(value);
    }

    public override string ToString() => Value;
}