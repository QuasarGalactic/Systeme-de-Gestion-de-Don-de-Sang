
namespace SGDS.Shared.Features.CentrePrelevement.DTOs;

using System;

public sealed class CentrePrelevementDto
{
    public Guid Id { get; set; }
    public string NomCentrePrelevement { get; set; } = string.Empty;
    public string CodeCentrePrelevement { get; set; } = string.Empty;
    public string TypeCentre { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public bool EstActif { get; set; }
    public Guid CroixRougeHaitienneId { get; set; }
}
