namespace SGDS.Shared.Features.Demandeur.Requests;

public class UpdateDemandeurRequest
{
    public string ServiceMedical { get; set; } = string.Empty;
    public bool EstActif { get; set; }
}
