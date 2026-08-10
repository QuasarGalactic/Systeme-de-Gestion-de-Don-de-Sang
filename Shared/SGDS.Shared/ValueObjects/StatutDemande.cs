
namespace SGDS.Shared.ValueObjects;

public sealed record StatutDemande
{
    public string Value { get; init; }

    private StatutDemande(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("Le statut de demande est obligatoire.", nameof(value));

        Value = value.Trim().ToUpperInvariant();
    }

    public static readonly StatutDemande EnAttente = new("EN_ATTENTE");
    public static readonly StatutDemande Validee = new("VALIDEE");
    public static readonly StatutDemande Rejetee = new("REJETEE");
    public static readonly StatutDemande Annulee = new("ANNULEE");

    public static StatutDemande FromValue(string value)
    {
        return value?.Trim().ToUpperInvariant() switch
        {
            "EN_ATTENTE" => EnAttente,
            "VALIDEE" => Validee,
            "REJETEE" => Rejetee,
            "ANNULEE" => Annulee,
            _ => throw new ArgumentException($"Statut invalide : {value}")
        };
    }

    public static StatutDemande Parse(string value) => FromValue(value);

    public override string ToString() => Value;
}