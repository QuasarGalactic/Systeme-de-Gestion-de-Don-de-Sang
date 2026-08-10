namespace SGDS.Shared.Features.Personne.DTOs;

using SGDS.Shared.Features.Partenaire.DTOs;
using SGDS.Shared.ValueObjects;

public class PersonneDto : PartenaireDto
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Cin { get; set; } = string.Empty;
    public string Nif { get; set; } = string.Empty;
    public Genre Genre { get; set; } = Genre.Masculin;
    public GroupeSanguin? GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public DateTime DateNaissance { get; set; }
    public string LieuNaissance { get; set; } = string.Empty;
}
