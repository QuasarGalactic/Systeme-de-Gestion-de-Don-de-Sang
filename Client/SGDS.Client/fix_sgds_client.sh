#!/bin/bash

set -e

echo "===================================="
echo " Correction SGDS Client DTO / NSwag "
echo "===================================="

ROOT="$HOME/All_.NET_Projects/SGDS"

cd "$ROOT"


echo "[1/8] Suppression bin obj..."
find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +


echo "[2/8] Recherche anciens namespaces DTO..."

grep -RIl "SGDS.Shared.Features" Client/SGDS.Client \
| while read file
do
    echo "Correction: $file"

    sed -i \
    -e 's/SGDS\.Shared\.DTOs\.Common/SGDS.Shared.Features.Common/g' \
    -e 's/SGDS\.Shared\.DTOs\.Demande/SGDS.Shared.Features.Demande.DTOs/g' \
    -e 's/SGDS\.Shared\.DTOs\.Demandeur/SGDS.Shared.Features.Demandeur.DTOs/g' \
    -e 's/SGDS\.Shared\.DTOs\.Donneur/SGDS.Shared.Features.Donneur.DTOs/g' \
    -e 's/SGDS\.Shared\.DTOs\.Personne/SGDS.Shared.Features.Personne.DTOs/g' \
    -e 's/SGDS\.Shared\.DTOs\.RendezVous/SGDS.Shared.Features.RendezVous.DTOs/g' \
    -e 's/SGDS\.Shared\.DTOs/SGDS.Shared.Features/g' \
    "$file"

done


echo "[3/8] Correction PagedRequestDto namespace..."

find Client/SGDS.Client \
-type f \
-name "*.cs" \
-exec sed -i \
's/SGDS.Shared.Features.Common.DTOs/SGDS.Shared.Features.Common/g' {} \;


echo "[4/8] Recherche composants Blazor invalides..."

find Client/SGDS.Client \
-type f \
-name "*.razor" \
| while read file
do

    basename=$(basename "$file" .razor)

    first=${basename:0:1}

    if [[ "$first" =~ [a-z] ]]; then
        echo "Composant invalide détecté : $file"

        newname="$(tr '[:lower:]' '[:upper:]' <<< ${basename:0:1})${basename:1}.razor"

        mv "$file" "$(dirname "$file")/$newname"

        echo "Renommé en $newname"
    fi

done


echo "[5/8] Vérification références Generated NSwag..."

if [ -d Client/SGDS.Client/Services/Api/Generated ]
then
    echo "Dossier NSwag trouvé"
else
    echo "Attention: dossier Generated absent"
fi


echo "[6/8] Restauration NuGet..."

dotnet restore


echo "[7/8] Nettoyage..."

dotnet clean


echo "[8/8] Compilation..."

dotnet build


echo ""
echo "===================================="
echo " Correction terminée "
echo "===================================="
