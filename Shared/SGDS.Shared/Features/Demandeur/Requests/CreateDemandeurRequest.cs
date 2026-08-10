namespace SGDS.Shared.Features.Demandeur.Requests;

public class CreateDemandeurRequest
{
    public Guid PartenaireId { get; set; }
    public string CodeDemandeur { get; set; } = string.Empty;
    public string ServiceMedical { get; set; } = string.Empty;
}
