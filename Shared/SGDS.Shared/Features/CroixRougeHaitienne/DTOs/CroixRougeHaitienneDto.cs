
namespace SGDS.Shared.Features.CroixRougeHaitienne.DTOs;

using System;

public record CroixRougeHaitienneDto
{
    public Guid Id { get; init; }
    public string NomSite { get; init; } = string.Empty;
    public string CodeCentre { get; init; } = string.Empty;
    public string Departement { get; init; } = string.Empty;
    public bool EstActif { get; init; }
}
