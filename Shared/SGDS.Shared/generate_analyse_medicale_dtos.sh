#!/usr/bin/env bash

set -e

GREEN='\033[0;32m'
BLUE='\033[0;34m'
YELLOW='\033[1;33m'
NC='\033[0m'

echo -e "${BLUE}=== Génération des DTOs et Requests pour AnalyseMedicale ===${NC}\n"

# Définition des répertoires cibles
TARGET_DIR="SGDS.Shared/Features/AnalyseMedicale"
DTOS_DIR="${TARGET_DIR}/DTOs"
REQUESTS_DIR="${TARGET_DIR}/Requests"

mkdir -p "$DTOS_DIR"
mkdir -p "$REQUESTS_DIR"

# -----------------------------------------------------------------------------
# 1. AnalyseMedicaleDto.cs
# -----------------------------------------------------------------------------
DTO_FILE="${DTOS_DIR}/AnalyseMedicaleDto.cs"
cat <<'EOF' > "$DTO_FILE"
namespace SGDS.Shared.Features.AnalyseMedicale.DTOs;

using System;

public class AnalyseMedicaleDto
{
    public Guid Id { get; set; }
    public string CodeAnalyse { get; set; } = string.Empty;
    public string TypeAnalyse { get; set; } = string.Empty;
    public bool EstConforme { get; set; }
    public DateTime DateAnalyse { get; set; }
    public string? Remarques { get; set; }
    public Guid PocheSangId { get; set; }

    // Propriétés d'audit
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? LastModifiedAt { get; set; }
    public string? LastModifiedBy { get; set; }
}
EOF
echo -e "${GREEN}[OK] Créé : ${DTO_FILE}${NC}"

# -----------------------------------------------------------------------------
# 2. CreateAnalyseMedicaleRequest.cs
# -----------------------------------------------------------------------------
CREATE_REQ_FILE="${REQUESTS_DIR}/CreateAnalyseMedicaleRequest.cs"
cat <<'EOF' > "$CREATE_REQ_FILE"
namespace SGDS.Shared.Features.AnalyseMedicale.Requests;

using System;

public class CreateAnalyseMedicaleRequest
{
    public Guid PocheSangId { get; set; }
    public string CodeAnalyse { get; set; } = string.Empty;
    public string TypeAnalyse { get; set; } = string.Empty;
    public bool EstConforme { get; set; }
    public DateTime DateAnalyse { get; set; } = DateTime.UtcNow;
    public string? Remarques { get; set; }
}
EOF
echo -e "${GREEN}[OK] Créé : ${CREATE_REQ_FILE}${NC}"

# -----------------------------------------------------------------------------
# 3. UpdateAnalyseMedicaleRequest.cs
# -----------------------------------------------------------------------------
UPDATE_REQ_FILE="${REQUESTS_DIR}/UpdateAnalyseMedicaleRequest.cs"
cat <<'EOF' > "$UPDATE_REQ_FILE"
namespace SGDS.Shared.Features.AnalyseMedicale.Requests;

using System;

public class UpdateAnalyseMedicaleRequest
{
    public Guid Id { get; set; }
    public string CodeAnalyse { get; set; } = string.Empty;
    public string TypeAnalyse { get; set; } = string.Empty;
    public bool EstConforme { get; set; }
    public DateTime DateAnalyse { get; set; }
    public string? Remarques { get; set; }
}
EOF
echo -e "${GREEN}[OK] Créé : ${UPDATE_REQ_FILE}${NC}"

echo -e "\n${BLUE}=== Génération terminée avec succès ! ===${NC}"
