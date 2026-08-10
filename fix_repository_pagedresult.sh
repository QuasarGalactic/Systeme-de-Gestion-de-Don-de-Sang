#!/bin/bash

echo "Correction Repository pagination..."

FILE="Server/SGDS.Server.Infrastructure/Persistence/Repositories/Repository.cs"

if [ ! -f "$FILE" ]; then
    echo "Erreur : fichier introuvable"
    exit 1
fi


# Remplacer namespace import
sed -i \
's/using SGDS.Shared.Models;/using SGDS.Shared.Features.Common.Responses;/' \
"$FILE"


# Remplacer ancien type
sed -i \
's/PagedListResponse/PagedResult/g' \
"$FILE"


echo "OK : Repository.cs"


echo "Nettoyage bin/obj..."

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +


echo "Build..."

dotnet restore

dotnet build
