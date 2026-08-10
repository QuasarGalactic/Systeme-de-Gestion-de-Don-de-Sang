#!/bin/bash

echo "================================="
echo " FIX IApiClient -> ISGDSApiClient"
echo " CLIENT SGDS uniquement"
echo "================================="

set -e

CLIENT_ROOT=$(pwd)

echo "[1] Vérification dossier Client"

if [ ! -d "Services" ]; then
    echo "Erreur: exécutez ce script depuis Client/SGDS.Client"
    exit 1
fi


echo "[2] Backup fichiers"

cp BaseServices/IBaseService.cs BaseServices/IBaseService.cs.bak 2>/dev/null || true
cp Services/DemandeService.cs Services/DemandeService.cs.bak 2>/dev/null || true


echo "[3] Correction BaseService"

if grep -q "IApiClient" BaseServices/IBaseService.cs; then

    sed -i 's/IApiClient/ISGDSApiClient/g' BaseServices/IBaseService.cs

    if ! grep -q "using SGDS.Client.Services.Api.Generated;" BaseServices/IBaseService.cs; then
        sed -i '1i using SGDS.Client.Services.Api.Generated;' BaseServices/IBaseService.cs
    fi

    echo "BaseService corrigé"
else
    echo "Aucune correction BaseService"
fi


echo "[4] Correction DemandeService"

if grep -q "IApiClient" Services/DemandeService.cs; then

    sed -i 's/IApiClient/ISGDSApiClient/g' Services/DemandeService.cs

    if ! grep -q "using SGDS.Client.Services.Api.Generated;" Services/DemandeService.cs; then
        sed -i '1i using SGDS.Client.Services.Api.Generated;' Services/DemandeService.cs
    fi

    echo "DemandeService corrigé"
else
    echo "Aucune correction DemandeService"
fi


echo "[5] Recherche références restantes"

grep -R "IApiClient" -n . \
    --exclude="*.bak" \
    || echo "OK : aucune référence IApiClient"


echo "[6] Nettoyage Client"

rm -rf bin obj


echo "[7] Build Client"

dotnet build


echo "================================="
echo " FIN"
echo "================================="
