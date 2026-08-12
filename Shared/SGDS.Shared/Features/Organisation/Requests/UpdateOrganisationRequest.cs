
namespace SGDS.Shared.Features.Organisation.Requests;

using SGDS.Shared.Features.Partenaire.Requests;

public class UpdateOrganisationRequest : UpdatePartenaireRequest
{
    public string NomOrganisation { get; private set; } = string.Empty;
    public string Nif { get; private set; } = string.Empty;
    public string Sigle { get; private set; } = string.Empty;               
    public string NomResponsable { get; private set; } = string.Empty;
}
