#!/bin/bash

set -e

ROOT="$HOME/All_.NET_Projects/SGDS"

cd "$ROOT"

CLIENT="Client/SGDS.Client"

echo "===================================="
echo " Correction CLIENT SGDS uniquement "
echo "===================================="


echo "[1/5] Nettoyage Client bin/obj uniquement"

find "$CLIENT" -type d \( -name bin -o -name obj \) -exec rm -rf {} +


echo "[2/5] Correction namespace IBaseService"

sed -i \
's/SGDS.Client.Services.Generated/SGDS.Client.Services.Api.Generated/g' \
"$CLIENT/BaseServices/IBaseService.cs"



echo "[3/5] Correction références DTO dans Client"

grep -RIl "SGDS.Shared.Features" "$CLIENT" \
| while read file
do
    echo "Modification : $file"

    sed -i \
    -e 's/SGDS\.Shared\.DTOs\.Common/SGDS.Shared.Features.Common/g' \
    -e 's/SGDS\.Shared\.DTOs\.Demande/SGDS.Shared.Features.Demande.DTOs/g' \
    -e 's/SGDS\.Shared\.DTOs\.Demandeur/SGDS.Shared.Features.Demandeur.DTOs/g' \
    -e 's/SGDS\.Shared\.DTOs\.Donneur/SGDS.Shared.Features.Donneur.DTOs/g' \
    -e 's/SGDS\.Shared\.DTOs\.Personne/SGDS.Shared.Features.Personne.DTOs/g' \
    -e 's/SGDS\.Shared\.DTOs\.RendezVous/SGDS.Shared.Features.RendezVous.DTOs/g' \
    "$file"

done



echo "[4/5] Ajout using dans client NSwag généré"

NSWAG="$CLIENT/Services/Api/Generated/SGDSApiClient.cs"


if [ -f "$NSWAG" ]; then

    sed -i '/using System = global::System;/a\
    using SGDS.Shared.Features.Demande.DTOs;\
    using SGDS.Shared.Features.Demandeur.DTOs;\
    using SGDS.Shared.Features.Personne.DTOs;\
    using SGDS.Shared.Features.Common.Responses;\
' "$NSWAG"

fi



echo "[5/5] Build Client"

dotnet build "$CLIENT"


echo "===================================="
echo " Fin correction Client uniquement "
echo "===================================="
