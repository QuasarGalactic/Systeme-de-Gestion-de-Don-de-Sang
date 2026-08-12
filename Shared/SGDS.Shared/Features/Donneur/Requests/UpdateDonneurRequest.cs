
namespace SGDS.Shared.Features.Donneur.Requests;

using SGDS.Shared.ValueObjects;

public class UpdateDonneurRequest
{
    public bool EstEligible { get; set; }
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public DateTime? DateDernierDon { get; set; }
}
