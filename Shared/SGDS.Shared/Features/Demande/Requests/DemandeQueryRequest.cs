
namespace SGDS.Shared.Features.Demande.Requests;

using SGDS.Shared.Features.Common;

public sealed record class DemandeQueryRequest : PagedRequestDto
{
    public string? Search { get; init; }
    public string? GroupeSanguin { get; init; }
    public bool UrgentOnly { get; init; }
}