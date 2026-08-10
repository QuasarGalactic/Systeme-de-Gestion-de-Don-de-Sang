
namespace SGDS.Shared.Features.Partenaire.DTOs;

using SGDS.Shared.ValueObjects;

public class PartenaireDto
{
    public Guid Id { get; set; }
    public TypePartenaire TypePartenaire { get; set; } = TypePartenaire.Personne;
    public string Telephone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; }
}
