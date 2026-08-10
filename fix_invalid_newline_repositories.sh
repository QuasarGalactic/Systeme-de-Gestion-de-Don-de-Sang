#!/bin/bash

set -e

echo "Correction des caractères \\n invalides dans les repositories..."

REPO_DIR="Server/SGDS.Server.Infrastructure/Persistence/Repositories"

find "$REPO_DIR" -name "*.cs" -type f | while read file
do
    if grep -q '\\nusing' "$file"; then
        echo "Correction : $file"

        sed -i 's/^\\nusing/using/' "$file"
    fi
done

echo "Nettoyage bin/obj..."

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

echo "Build..."

dotnet build
