
namespace SGDS.Shared.ValueObjects;

using System;
using System.Collections.Generic;
using System.Linq;

public sealed record StatutPoche
{
    public string Value { get; init; }

    private StatutPoche(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le statut de poche est obligatoire.", nameof(value));

        Value = value.Trim();
    }

    public static readonly StatutPoche EnStock = new("EN_STOCK");
    public static readonly StatutPoche Disponible = new("DISPONIBLE");
    public static readonly StatutPoche Delivree = new("DELIVREE");
    public static readonly StatutPoche MiseAuRebut = new("MISE_AU_REBUT");
    public static readonly StatutPoche Perime = new("PERIME");

    public static readonly IReadOnlyList<StatutPoche> Liste = new List<StatutPoche>
    {
        EnStock,
        Disponible,
        Delivree,
        MiseAuRebut,
        Perime
    }.AsReadOnly();

    public static StatutPoche FromValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le statut de poche est obligatoire.", nameof(value));

        return Liste.FirstOrDefault(
            statut => statut.Value.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Statut poche invalide : {value}");
    }

    public static StatutPoche Parse(string value)
    {
        return FromValue(value);
    }

    public override string ToString() => Value;
}