
namespace SGDS.Shared.Features.ProduitSanguin.DTOs;

using SGDS.Shared.ValueObjects;

public class ProduitSanguinDto
{
    public Guid Id { get; set; }
    public Guid PocheSangId { get; set; }
    public string CodeProduit { get; set; } = string.Empty;
    public TypeProduitSanguin TypeProduit { get; set; } = TypeProduitSanguin.GlobuleRouge;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public DateTime DatePreparation { get; set; }
    public DateTime DateExpiration { get; set; }
    public bool EstPerime { get; set; }
    public DateTime DateCreation { get; set; }
}
