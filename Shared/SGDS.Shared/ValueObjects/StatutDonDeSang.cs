
namespace SGDS.Shared.ValueObjects;

public sealed record StatutDonDeSang
{
    public string Value { get; init; }

    private StatutDonDeSang(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le statut du don est obligatoire.", nameof(value));

        Value = value.Trim();
    }

    public static readonly StatutDonDeSang EnCours = new("EN_COURS");
    public static readonly StatutDonDeSang Valide = new("VALIDE");
    public static readonly StatutDonDeSang Rejete = new("REJETE");
    public static readonly StatutDonDeSang Archive = new("ARCHIVE");

    public static readonly IReadOnlyList<StatutDonDeSang> Liste = new List<StatutDonDeSang>
    {
        EnCours,
        Valide,
        Rejete,
        Archive
    }.AsReadOnly();

    public static StatutDonDeSang FromValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le statut du don est obligatoire.", nameof(value));

        return Liste.FirstOrDefault(
            statut => statut.Value.Equals(value.Trim(), StringComparison.OrdinalIgnoreCase))
            ?? throw new ArgumentException($"Statut don de sang invalide : {value}");
    }

    public static StatutDonDeSang Parse(string value)
    {
        return FromValue(value);
    }

    public override string ToString() => Value;
}