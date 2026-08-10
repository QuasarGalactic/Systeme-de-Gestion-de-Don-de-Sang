
namespace SGDS.Shared.Features.Partenaire.Requests;

using SGDS.Shared.ValueObjects;

public class CreatePartenaireRequest
{
    public TypePartenaire TypePartenaire { get; set; } = TypePartenaire.Personne;
    public string Telephone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
}
