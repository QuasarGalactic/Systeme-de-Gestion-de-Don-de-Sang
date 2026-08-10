#!/bin/bash

set -e

echo "Correction des mappings DTO..."

PROJECT_ROOT="$HOME/All_.NET_Projects/SGDS"

cd "$PROJECT_ROOT"

#########################################
# Correction DonneurMappingExtensions.cs
#########################################

DONNEUR_FILE="Server/SGDS.Server.Application/Mappers/DonneurMappingExtensions.cs"

cat > "$DONNEUR_FILE" <<'EOF'
namespace SGDS.Server.Application.Mappers;

using SGDS.Shared.Features.Donneur.DTOs;

using SGDS.Server.Domain.Identite.Entities;

public static class DonneurMappingExtensions
{
    public static DonneurDto ToDto(this Donneur donneur)
    {
        return new DonneurDto(
            Id: donneur.Id,
            Nom: donneur.Personne.Nom,
            GroupeSanguin: donneur.GroupeSanguin.ToString()
        );
    }
}
EOF

echo "OK : DonneurMappingExtensions.cs"


#########################################
# Correction GetDemandeurByIdQueryHandler
#########################################

DEMANDEUR_FILE="Server/SGDS.Server.Application/Features/Demandeur/Queries/GetDemandeurById/GetDemandeurByIdQueryHandler.cs"

cat > "$DEMANDEUR_FILE" <<'EOF'
namespace SGDS.Server.Application.Features.Demandeur.Queries.GetDemandeurById;

using MediatR;

using SGDS.Server.Application.Interfaces;

using SGDS.Shared.Features.Demandeur.DTOs;


public sealed class GetDemandeurByIdQueryHandler 
    : IRequestHandler<GetDemandeurByIdQuery, DemandeurDto?>
{
    private readonly IDemandeurRepository _demandeurRepository;


    public GetDemandeurByIdQueryHandler(
        IDemandeurRepository demandeurRepository)
    {
        _demandeurRepository = demandeurRepository;
    }


    public async Task<DemandeurDto?> Handle(
        GetDemandeurByIdQuery request,
        CancellationToken cancellationToken)
    {
        var demandeur = await _demandeurRepository
            .GetByIdAsync(request.Id, cancellationToken);


        if (demandeur == null)
        {
            return null;
        }


        return new DemandeurDto(
            Id: demandeur.Id,
            Nom: demandeur.Partenaire.Designation
        );
    }
}
EOF

echo "OK : GetDemandeurByIdQueryHandler.cs"


#########################################
# Nettoyage
#########################################

echo "Nettoyage bin/obj..."

find . -type d \( -name "bin" -o -name "obj" \) -exec rm -rf {} +


echo "Correction DTO terminée."
echo "Lancement du build..."

dotnet build
