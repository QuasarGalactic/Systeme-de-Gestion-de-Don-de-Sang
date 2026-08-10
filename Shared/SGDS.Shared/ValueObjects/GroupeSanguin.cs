
namespace SGDS.Shared.ValueObjects;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

public sealed record GroupeSanguin
{
    public string Code { get; init; } = string.Empty;

    // 1. Indiquer explicitement au sérialiseur JSON d'utiliser ce constructeur
    [JsonConstructor]
    public GroupeSanguin(string code)
    {
        var normalizedCode = code?.Trim().ToUpperInvariant() ?? string.Empty;

        if (!EstValide(normalizedCode))
            throw new ArgumentException($"Groupe sanguin invalide : '{code}'. Valeurs acceptées : 'A+', 'A-', 'B+', 'B-', 'AB+', 'AB-', 'O+' ou 'O-'.");

        Code = normalizedCode;
    }

    // 2. Constructeur sans paramètre public requis pour la désérialisation par défaut & EF Core
    public GroupeSanguin() { }

    // --- LISTE DES GROUPES VALIDES ---
    public static readonly IReadOnlyList<string> Liste = new List<string>
    {
        "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-"
    }.AsReadOnly();

    // --- INSTANCES PRÉDÉFINIES (Flyweight Pattern) ---
    public static readonly GroupeSanguin APos = new("A+");
    public static readonly GroupeSanguin ANeg = new("A-");
    public static readonly GroupeSanguin BPos = new("B+");
    public static readonly GroupeSanguin BNeg = new("B-");
    public static readonly GroupeSanguin ABPos = new("AB+");
    public static readonly GroupeSanguin ABNeg = new("AB-");
    public static readonly GroupeSanguin OPos = new("O+");
    public static readonly GroupeSanguin ONeg = new("O-");

    public static bool EstValide(string? code)
    {
        return !string.IsNullOrWhiteSpace(code)
            && Liste.Contains(code.Trim().ToUpperInvariant());
    }

    public static GroupeSanguin FromCode(string code)
    {
        return new GroupeSanguin(code);
    }

    // Conversion implicite pour une utilisation transparente en string
    public static implicit operator string(GroupeSanguin groupeSanguin) => groupeSanguin?.Code ?? string.Empty;

    public override string ToString() => Code;
}