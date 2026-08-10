namespace SGDS.Shared.Features.CentrePrelevement.Requests;

using System;

public sealed class CreateCentrePrelevementRequest
{
    public string NomCentrePrelevement { get; set; } = string.Empty;
    public string CodeCentrePrelevement { get; set; } = string.Empty;
    public string TypeCentre { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public string Telephone { get; set; } = string.Empty;
    public Guid CroixRougeHaitienneId { get; set; }
}
