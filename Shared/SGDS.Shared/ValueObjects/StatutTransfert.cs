
namespace SGDS.Domain.ValueObjects;

public record StatutTransfert
{
    public static StatutTransfert EnAttente => new("EN_ATTENTE");
    public static StatutTransfert EnTransit => new("EN_TRANSIT");
    public static StatutTransfert Recu => new("RECU");
    public static StatutTransfert Annule => new("ANNULE");

    public string Valeur { get; init; }

    // Private constructor pour forcer l'utilisation de la factory ou des propriétés statiques
    private StatutTransfert(string valeur)
    {
        Valeur = valeur;
    }

    public static StatutTransfert FromString(string code) => code switch
    {
        "EN_ATTENTE" => EnAttente,
        "EN_TRANSIT" => EnTransit,
        "RECU" => Recu,
        "ANNULE" => Annule,
        _ => throw new ArgumentException($"Statut de transfert inconnu : {code}")
    };

    // Override optionnel de ToString() pour un affichage propre dans les logs ou l'UI
    public override string ToString() => Valeur;
}