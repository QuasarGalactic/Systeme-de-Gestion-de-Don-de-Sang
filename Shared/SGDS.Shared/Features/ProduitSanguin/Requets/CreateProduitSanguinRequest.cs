
namespace SGDS.Shared.Features.ProduitSanguin.Requests;

using SGDS.Shared.ValueObjects;

public class CreateProduitSanguinRequest
{
    public Guid PocheSangId { get; set; }
    public string CodeProduit { get; set; } = string.Empty;
    public TypeProduitSanguin TypeProduit { get; set; } = TypeProduitSanguin.GlobuleRouge;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public DateTime DatePreparation { get; set; } = DateTime.UtcNow;
    public DateTime DateExpiration { get; set; }
}