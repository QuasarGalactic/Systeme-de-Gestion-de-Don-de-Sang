#!/bin/bash

set -e

cd ~/All_.NET_Projects/SGDS

echo "Correction exacte des erreurs restantes..."

####################################
# PersonneMappingExtensions
####################################

cat > Server/SGDS.Server.Application/Mappers/PersonneMappingExtensions.cs <<'EOF'
namespace SGDS.Server.Application.Mappers;

using SGDS.Shared.Features.Personne.DTOs;
using SGDS.Server.Domain.Identite.Entities;

public static class PersonneMappingExtensions
{
    public static PersonneDto ToDto(this Personne personne)
    {
        return new PersonneDto(
            Id: personne.Id,
            Nom: personne.Nom,
            Prenom: personne.Prenom,
            CIN: personne.CIN
        );
    }
}
EOF


echo "OK PersonneMappingExtensions"


####################################
# QueryableExtensions
####################################

sed -i \
-e 's/request\.PageNumberSize/request.PageSize/g' \
-e 's/request\.PageNumber/request.PageNumber/g' \
Server/SGDS.Server.Application/Common/Extensions/QueryableExtensions.cs


echo "OK QueryableExtensions"


####################################
# Nettoyage
####################################

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

dotnet build
