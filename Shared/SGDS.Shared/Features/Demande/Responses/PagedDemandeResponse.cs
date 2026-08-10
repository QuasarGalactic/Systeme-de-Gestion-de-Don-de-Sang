namespace SGDS.Shared.Features.Demande.Responses;

using SGDS.Shared.Features.Demande.DTOs;

public sealed record PagedDemandeResponse(
    IReadOnlyList<DemandeDto> Items,
    int TotalCount,
    int PageNumber,
    int PageSize
)
{
    public int TotalPages =>
        (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasPreviousPage =>
        PageNumber > 1;

    public bool HasNextPage =>
        PageNumber < TotalPages;
}
