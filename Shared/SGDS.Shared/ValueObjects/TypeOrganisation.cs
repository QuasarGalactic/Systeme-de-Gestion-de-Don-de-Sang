
namespace SGDS.Shared.ValueObjects;

using System;
using System.Text.Json.Serialization;

public sealed record TypeOrganisation
{
    public string Value { get; init; }

    private TypeOrganisation(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "La valeur du type d'organisation est obligatoire.",
                nameof(value));

        Value = value.Trim().ToUpperInvariant();
    }

    public static readonly TypeOrganisation Hopital =
        new("HOPITAL");

    public static readonly TypeOrganisation Clinique =
        new("CLINIQUE");

    public static readonly TypeOrganisation Autre =
        new("AUTRE");

    public static TypeOrganisation FromString(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(
                "Le type d'organisation est obligatoire.",
                nameof(value));

        return value.Trim().ToUpperInvariant() switch
        {
            "HOPITAL" => Hopital,
            "CLINIQUE" => Clinique,
            "AUTRE" => Autre,
            _ => throw new ArgumentException(
                $"Type d'organisation inconnu : {value}",
                nameof(value))
        };
    }

    public override string ToString()
        => Value;
}