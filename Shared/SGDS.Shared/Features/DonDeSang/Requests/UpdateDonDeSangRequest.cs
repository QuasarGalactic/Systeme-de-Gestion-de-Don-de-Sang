
namespace SGDS.Shared.Features.DonDeSang.Requests;

using SGDS.Shared.ValueObjects;

public class UpdateDonDeSangRequest
{
    public StatutDonDeSang Statut { get; set; } = StatutDonDeSang.EnCours;
}
