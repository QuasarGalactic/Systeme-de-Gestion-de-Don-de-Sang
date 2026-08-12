
namespace SGDS.Shared.Features.CroixRougeHaitienne.Requests;

public record UpdateCroixRougeHaitienneRequest
{
    public string NomSite { get; init; } = string.Empty;
    public string CodeCentre { get; init; } = string.Empty;
    public string Departement { get; init; } = string.Empty;
    public bool EstActif { get; init; }
}
