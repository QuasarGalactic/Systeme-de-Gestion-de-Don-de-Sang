
namespace SGDS.Shared.Features.PocheSang.Requests;

using SGDS.Shared.ValueObjects;

public class CreatePocheSangRequest
{
    public Guid DonDeSangId { get; set; }
    public string NumeroPoche { get; set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
}
