
namespace SGDS.Shared.Features.Organisation.DTOs;

using SGDS.Shared.Features.Partenaire.DTOs;

public class OrganisationDto : PartenaireDto
{
    public string NomOrganisation { get; private set; } = string.Empty;
    public string Nif { get; private set; } = string.Empty;
    public string Sigle { get; private set; } = string.Empty;               
    public string NomResponsable { get; private set; } = string.Empty;
}
