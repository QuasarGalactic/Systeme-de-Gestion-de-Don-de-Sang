#!/bin/bash

set -e

echo "Correction des lignes \\nusing..."

FILES=(
"Server/SGDS.Server.Infrastructure/Persistence/Repositories/DemandeRepository.cs"
"Server/SGDS.Server.Infrastructure/Persistence/Repositories/DonneurRepository.cs"
)

for file in "${FILES[@]}"
do
    echo "Correction : $file"

    sed -i 's#\\nusing SGDS.Shared.Features.Common.Responses;#using SGDS.Shared.Features.Common.Responses;#' "$file"

done

echo "Vérification..."

grep -R "\\\\nusing" Server/SGDS.Server.Infrastructure/Persistence/Repositories || true


echo "Nettoyage bin/obj..."

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

echo "Build..."

dotnet build
