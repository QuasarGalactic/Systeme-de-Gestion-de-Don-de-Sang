
namespace SGDS.Shared.Features.DonDeSang.DTOs;

using SGDS.Shared.ValueObjects;

public class DonDeSangDto
{
    public Guid Id { get; set; }
    public Guid DonneurId { get; set; }
    public Guid CentrePrelevementId { get; set; }
    public decimal QuantitePreleveeMl { get; set; }
    public DateTime DateDon { get; set; }
    public StatutDonDeSang Statut { get; set; } = StatutDonDeSang.EnCours;
    public DateTime DateCreation { get; set; }
}
