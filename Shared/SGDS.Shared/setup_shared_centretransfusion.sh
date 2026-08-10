mkdir -p SGDS.Shared/Features/CentrePrelevement/DTOs SGDS.Shared/Features/CentrePrelevement/Requests

cat << 'CSHARP' > SGDS.Shared/Features/CentrePrelevement/DTOs/CentrePrelevementDto.cs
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
CSHARP

cat << 'CSHARP' > SGDS.Shared/Features/CentrePrelevement/Requests/CreateCentrePrelevementRequest.cs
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
CSHARP

cat << 'CSHARP' > SGDS.Shared/Features/CentrePrelevement/Requests/UpdateCentrePrelevementRequest.cs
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
CSHARP

echo "✅ Arborescence et fichiers Shared créés avec succès !"
