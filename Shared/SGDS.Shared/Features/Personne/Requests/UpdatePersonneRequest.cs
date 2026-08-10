namespace SGDS.Shared.Features.Personne.Requests;

using SGDS.Shared.Features.Partenaire.Requests;
using SGDS.Shared.ValueObjects;

public class UpdatePersonneRequest : UpdatePartenaireRequest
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
