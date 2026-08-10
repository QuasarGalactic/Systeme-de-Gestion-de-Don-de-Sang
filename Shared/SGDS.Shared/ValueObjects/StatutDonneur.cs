
namespace SGDS.Shared.ValueObjects;

using System;
using System.Collections.Generic;
using System.Linq;

public sealed record StatutDonneur(string Value)
{
    public static readonly StatutDonneur Actif = new("ACTIF");
    public static readonly StatutDonneur Suspendu = new("SUSPENDU");
    public static readonly StatutDonneur Eligible = new("ELIGIBLE");

    public static readonly IReadOnlyList<StatutDonneur> Liste = new List<StatutDonneur>
    {
        Actif,
        Suspendu,
        Eligible
    }.AsReadOnly();

    public static StatutDonneur FromValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le statut donneur est obligatoire.", nameof(value));

        return Liste.FirstOrDefault(
            statut => statut.Value.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Statut donneur invalide : {value}");
    }

    public static bool TryParse(string value, out StatutDonneur? result)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            result = null;
            return false;
        }

        result = Liste.FirstOrDefault(
            statut => statut.Value.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase));

        return result != null;
    }

    public static StatutDonneur Parse(string value)
    {
        return FromValue(value);
    }

    public override string ToString() => Value;
}