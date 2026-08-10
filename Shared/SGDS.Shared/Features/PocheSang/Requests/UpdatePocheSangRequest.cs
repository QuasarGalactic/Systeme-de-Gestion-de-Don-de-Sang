
namespace SGDS.Shared.Features.PocheSang.Requests;

using SGDS.Shared.ValueObjects;

public class UpdatePocheSangRequest
{
    public StatutPoche Statut { get; set; } = StatutPoche.EnStock;
}
