cat << 'EOF' > generate_shared_croixrougehaitienne.sh
#!/bin/bash

# -----------------------------------------------------------------------------
# Script Bash - Génération de SGDS.Shared pour CroixRougeHaitienne
# -----------------------------------------------------------------------------

# 1. Définition des chemins
SHARED_DTO_PATH="SGDS.Shared/Features/CroixRougeHaitienne/DTOs"
SHARED_REQUEST_PATH="SGDS.Shared/Features/CroixRougeHaitienne/Requests"

# 2. Création des dossiers
echo -e "\033[1;34m--> Création des dossiers dans SGDS.Shared...\033[0m"
mkdir -p "$SHARED_DTO_PATH"
mkdir -p "$SHARED_REQUEST_PATH"

# 3. Génération des fichiers

# --- DTO ---
cat << 'CS' > "$SHARED_DTO_PATH/CroixRougeHaitienneDto.cs"
namespace SGDS.Shared.Features.CroixRougeHaitienne.DTOs;

using System;

public record CroixRougeHaitienneDto
{
    public Guid Id { get; init; }
    public string NomSite { get; init; } = string.Empty;
    public string CodeCentre { get; init; } = string.Empty;
    public string Departement { get; init; } = string.Empty;
    public bool EstActif { get; init; }
}
CS

# --- REQUESTS ---
cat << 'CS' > "$SHARED_REQUEST_PATH/CreateCroixRougeHaitienneRequest.cs"
namespace SGDS.Shared.Features.CroixRougeHaitienne.Requests;

public record CreateCroixRougeHaitienneRequest
{
    public string NomSite { get; init; } = string.Empty;
    public string CodeCentre { get; init; } = string.Empty;
    public string Departement { get; init; } = string.Empty;
}
CS

cat << 'CS' > "$SHARED_REQUEST_PATH/UpdateCroixRougeHaitienneRequest.cs"
namespace SGDS.Shared.Features.CroixRougeHaitienne.Requests;

public record UpdateCroixRougeHaitienneRequest
{
    public string NomSite { get; init; } = string.Empty;
    public string CodeCentre { get; init; } = string.Empty;
    public string Departement { get; init; } = string.Empty;
    public bool EstActif { get; init; }
}
CS

echo -e "\033[1;32m✅ Structure SGDS.Shared générée avec succès sur Ubuntu !\033[0m"
EOF

chmod +x generate_shared_croixrougehaitienne.sh
./generate_shared_croixrougehaitienne.sh
