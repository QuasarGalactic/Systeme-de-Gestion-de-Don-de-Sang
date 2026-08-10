
namespace SGDS.Shared.ValueObjects;

using System.Text.Json.Serialization;

public sealed record CoordonneesContact
{
    public string? Telephone { get; init; }
    public string? Email { get; init; }
    public string? Adresse { get; init; }

    // Constructeur sans argument requis par EF Core
    public CoordonneesContact() { }

    [JsonConstructor]
    public CoordonneesContact(string? telephone, string? email, string? adresse)
    {
        Telephone = string.IsNullOrWhiteSpace(telephone) ? null : telephone.Trim();
        Email = string.IsNullOrWhiteSpace(email) ? null : email.Trim().ToLowerInvariant();
        Adresse = string.IsNullOrWhiteSpace(adresse) ? null : adresse.Trim();
    }

    public static CoordonneesContact Creer(string? telephone, string? email, string? adresse)
    {
        return new CoordonneesContact(telephone, email, adresse);
    }

    [JsonIgnore]
    public bool EstRenseigne => !string.IsNullOrEmpty(Telephone) || 
                                !string.IsNullOrEmpty(Email) || 
                                !string.IsNullOrEmpty(Adresse);
}