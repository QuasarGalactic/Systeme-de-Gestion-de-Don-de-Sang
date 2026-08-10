#!/bin/bash

echo "Suppression des imports Shared.Common inutiles..."

FILES=(
"Server/SGDS.Server.Application/Interfaces/IDemandeurRepository.cs"
"Server/SGDS.Server.Application/Interfaces/IDonDeSangRepository.cs"
)

for file in "${FILES[@]}"
do
    sed -i '/using SGDS.Shared.Features.Common;/d' "$file"
done

echo "Terminé."
