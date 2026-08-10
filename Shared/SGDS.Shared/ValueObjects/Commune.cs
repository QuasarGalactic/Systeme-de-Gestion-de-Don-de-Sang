
namespace SGDS.Shared.ValueObjects;

public record Commune
{
    public string Nom { get; }
    public string CodePostal { get; }

    public Commune(string nom, string codePostal)
    {
        if (string.IsNullOrWhiteSpace(nom)) throw new ArgumentException("Le nom de la commune est requis.");
        
        Nom = nom.Trim();
        CodePostal = codePostal?.Trim() ?? string.Empty;
    }

    public override string ToString() => $"{Nom} ({CodePostal})";
}