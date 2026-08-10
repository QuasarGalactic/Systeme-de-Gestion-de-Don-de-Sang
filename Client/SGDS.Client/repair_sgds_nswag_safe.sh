#!/bin/bash

set -e

echo "========================================"
echo " REPAIR SGDS NSwag SAFE"
echo "========================================"

ROOT=$(pwd)

GENERATED="Services/Api/Generated/SGDSApiClient.cs"

if [ ! -f "$GENERATED" ]; then
    echo "ERREUR : fichier NSwag introuvable"
    exit 1
fi


echo
echo "[1] Backup actuel"

BACKUP="${GENERATED}.backup.$(date +%Y%m%d_%H%M%S)"

cp "$GENERATED" "$BACKUP"

echo "Backup:"
echo "$BACKUP"



echo
echo "[2] Recherche backup précédent"

OLD_BACKUP=$(ls -t Services/Api/Generated/SGDSApiClient.cs.bak* 2>/dev/null | head -1 || true)


echo
echo "[3] Vérification structure NSwag"


if ! grep -q "interface ISGDSApiClient" "$GENERATED"
then
    echo "Interface ISGDSApiClient absente"

    if [ -n "$OLD_BACKUP" ]
    then
        echo "Restauration ancien backup"
        cp "$OLD_BACKUP" "$GENERATED"
    else
        echo "Aucun backup valide trouvé"
        echo "Régénération NSwag nécessaire"
    fi
fi



echo
echo "[4] Correction références API"

find . \
-name "*.cs" \
-not -path "./obj/*" \
-not -path "./bin/*" \
-exec sed -i 's/\bIApiClient\b/ISGDSApiClient/g' {} \;



echo
echo "[5] Correction DemandeService"

if [ -f Services/DemandeService.cs ]
then
    sed -i 's/IApiClient/ISGDSApiClient/g' \
    Services/DemandeService.cs
fi



echo
echo "[6] Correction BaseService"

if [ -f BaseServices/IBaseService.cs ]
then
    sed -i 's/IApiClient/ISGDSApiClient/g' \
    BaseServices/IBaseService.cs
fi



echo
echo "[7] Nettoyage using NSwag"

python3 <<'PY'

from pathlib import Path

file = Path("Services/Api/Generated/SGDSApiClient.cs")

if file.exists():

    lines=file.read_text().splitlines()

    seen=set()
    result=[]

    for line in lines:

        if line.startswith("using "):

            if line in seen:
                continue

            seen.add(line)

        result.append(line)


    file.write_text("\n".join(result)+"\n")

PY



echo
echo "[8] Ajout ProblemDetails"

if grep -q "ProblemDetails" "$GENERATED"
then

    if ! grep -q "using Microsoft.AspNetCore.Mvc;" "$GENERATED"
    then

        sed -i '1i using Microsoft.AspNetCore.Mvc;' "$GENERATED"

        echo "ProblemDetails namespace ajouté"

    fi

fi



echo
echo "[9] Vérification Requests Shared"

echo "Requests disponibles :"

find ../../../../Shared \
-path "*Requests*" \
-name "*.cs" \
-print 2>/dev/null || true



echo
echo "[10] Nettoyage build"

rm -rf bin obj


dotnet clean



echo
echo "[11] Build"

dotnet build



echo
echo "========================================"
echo " REPAIR TERMINE"
echo "========================================"
