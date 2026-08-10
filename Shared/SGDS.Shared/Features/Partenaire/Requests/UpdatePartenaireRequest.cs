
namespace SGDS.Shared.Features.Partenaire.Requests;

using SGDS.Shared.ValueObjects;

public class UpdatePartenaireRequest
{
    public string Telephone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
}
