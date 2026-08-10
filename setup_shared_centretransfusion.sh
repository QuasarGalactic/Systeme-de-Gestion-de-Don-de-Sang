#!/bin/bash

# Arrêter le script en cas d'erreur
set -e

echo "🚀 Création de la structure pour CentrePrelevement dans SGDS.Shared..."

# 1. Création des répertoires
mkdir -p SGDS.Shared/Features/CentrePrelevement/DTOs
mkdir -p SGDS.Shared/Features/CentrePrelevement/Requests

# ------------------------------------------------------------------
# 2. DTO : CentrePrelevementDto.cs
# ------------------------------------------------------------------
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

# ------------------------------------------------------------------
# 3. Request : CreateCentrePrelevementRequest.cs
# ------------------------------------------------------------------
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

# ------------------------------------------------------------------
# 4. Request : UpdateCentrePrelevementRequest.cs
# ------------------------------------------------------------------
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

echo "✅ Fichiers générés avec succès dans SGDS.Shared !"
