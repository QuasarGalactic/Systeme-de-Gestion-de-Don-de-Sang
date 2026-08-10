
namespace SGDS.Shared.Features.CentrePrelevement.Requests;

using System;

public sealed class UpdateCentrePrelevementRequest
{
    public string NomCentrePrelevement { get; set; } = string.Empty;
    public string CodeCentrePrelevement { get; set; } = string.Empty;
    public string TypeCentre { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public bool EstActif { get; set; }
}
