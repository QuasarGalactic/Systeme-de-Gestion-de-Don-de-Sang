
namespace SGDS.Shared.Features.PocheSang.DTOs;

using SGDS.Shared.Features.ProduitSanguin.DTOs;
using SGDS.Shared.ValueObjects;

public class PocheSangDto
{
    public Guid Id { get; set; }
    public Guid DonDeSangId { get; set; }
    public string NumeroPoche { get; set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public StatutPoche Statut { get; set; } = StatutPoche.EnStock;
    public DateTime DateCreation { get; set; }
    public List<ProduitSanguinDto> ProduitsSanguins { get; set; } = new();
}
