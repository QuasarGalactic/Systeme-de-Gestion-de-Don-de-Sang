#!/bin/bash

echo "======================================"
echo " FIX CLIENT SGDS NSwag uniquement"
echo "======================================"

CLIENT_DIR=$(pwd)

echo "[1/6] Nettoyage Client uniquement"

rm -rf bin obj

rm -rf Services/Api/Generated/bin
rm -rf Services/Api/Generated/obj


echo "[2/6] Correction namespace NSwag"

NSWAG_FILE="Services/Api/Generated/SGDSApiClient.cs"

if [ -f "$NSWAG_FILE" ]; then

    sed -i '/using System = global::System;/a\
    using SGDS.Shared.Features.Demande.DTOs;\
    using SGDS.Shared.Features.Demandeur.DTOs;\
    using SGDS.Shared.Features.Personne.DTOs;\
    using SGDS.Shared.Features.Common.Responses;\
    using SGDS.Shared.Features.Common;\
    using SGDS.Shared.Features.Demande.Requests;\
    using SGDS.Shared.Features.Demandeur.Requests;\
    using SGDS.Shared.Features.Personne.Requests;' \
    "$NSWAG_FILE"

fi



echo "[3/6] Correction IBaseService"

BASE="BaseServices/IBaseService.cs"

if [ -f "$BASE" ]; then

sed -i 's/using SGDS.Client.Services.Generated;/using SGDS.Client.Services.Api.Generated;/' "$BASE"

fi



echo "[4/6] Correction PagedResult namespace"

grep -rl "PagedResultOfDemandeDto" Services/Api/Generated \
| xargs sed -i 's/PagedResultOfDemandeDto/PagedResult<DemandeDto>/g'



echo "[5/6] Vérification références Client"

grep -R "SGDS.Shared.Features" -l . \
| xargs -r sed -i \
's/SGDS.Shared.Features/SGDS.Shared.Features/g'



echo "[6/6] Build Client"

dotnet restore

dotnet build

echo "======================================"
echo " FIN"
echo "======================================"
