
namespace SGDS.Shared.Features.Donneur.Requests;

using SGDS.Shared.ValueObjects;

public class CreateDonneurRequest
{
    public Guid PartenaireId { get; set; }
    public string CodeDonneur { get; set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
}
