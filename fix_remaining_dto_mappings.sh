#!/bin/bash

set -e

echo "Correction des derniers mappings DTO..."

PROJECT_ROOT="$HOME/All_.NET_Projects/SGDS"

cd "$PROJECT_ROOT"


#########################################
# Correction PersonneMappingExtensions.cs
#########################################

PERSONNE_FILE="Server/SGDS.Server.Application/Mappers/PersonneMappingExtensions.cs"

cat > "$PERSONNE_FILE" <<'EOF'
namespace SGDS.Server.Application.Mappers;

using SGDS.Shared.Features.Personne.DTOs;

using SGDS.Server.Domain.Identite.Entities;


public static class PersonneMappingExtensions
{
    public static PersonneDto ToDto(this Personne personne)
    {
        return new PersonneDto(
            Id: personne.Id,
            Nom: personne.Nom
        );
    }
}
EOF

echo "OK : PersonneMappingExtensions.cs"



#########################################
# Correction GetAllDemandeurQueryHandler.cs
#########################################

DEMANDEUR_ALL_FILE="Server/SGDS.Server.Application/Features/Demandeur/Queries/GetAllDemandeur/GetAllDemandeurQueryHandler.cs"

python3 <<'PY'
from pathlib import Path

file = Path(
"Server/SGDS.Server.Application/Features/Demandeur/Queries/GetAllDemandeur/GetAllDemandeurQueryHandler.cs"
)

text = file.read_text()

start = text.find("return new DemandeurDto(")

if start != -1:
    end = text.find(");", start)

    replacement = """return new DemandeurDto(
                Id: demandeur.Id,
                Nom: demandeur.Partenaire.Designation
            );"""

    text = text[:start] + replacement + text[end+2:]

file.write_text(text)
PY

echo "OK : GetAllDemandeurQueryHandler.cs"



#########################################
# Correction Pagination
#########################################

QUERY_FILE="Server/SGDS.Server.Application/Common/Extensions/QueryableExtensions.cs"

sed -i 's/request\.Page/request.PageNumber/g' "$QUERY_FILE"

echo "OK : QueryableExtensions.cs"



#########################################
# Nettoyage
#########################################

find . -type d \( -name "bin" -o -name "obj" \) -exec rm -rf {} +

echo "Build..."

dotnet build
