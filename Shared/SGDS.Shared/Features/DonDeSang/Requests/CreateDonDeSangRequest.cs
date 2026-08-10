
namespace SGDS.Shared.Features.DonDeSang.Requests;

public class CreateDonDeSangRequest
{
    public Guid DonneurId { get; set; }
    public Guid CentrePrelevementId { get; set; }
    public decimal QuantitePreleveeMl { get; set; }
    public DateTime DateDon { get; set; } = DateTime.UtcNow;
}
