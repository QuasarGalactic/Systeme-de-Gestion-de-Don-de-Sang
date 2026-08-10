namespace SGDS.Shared.Features.Demandeur.DTOs;

public class DemandeurDto
{
    public Guid Id { get; set; }
    public Guid PartenaireId { get; set; }
    public string CodeDemandeur { get; set; } = string.Empty;
    public string ServiceMedical { get; set; } = string.Empty;
    public bool EstActif { get; set; }
}
