
namespace SGDS.Shared.Features.Donneur.DTOs;

using SGDS.Shared.ValueObjects;

public class DonneurDto
{
    public Guid Id { get; set; }
    public Guid PartenaireId { get; set; }
    public string CodeDonneur { get; set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public bool EstEligible { get; set; }
    public DateTime? DateDernierDon { get; set; }
    public int NombreDonsEffectues { get; set; }
}
