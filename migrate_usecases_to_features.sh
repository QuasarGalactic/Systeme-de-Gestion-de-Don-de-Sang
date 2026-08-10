#!/bin/bash

set -e

PROJECT="Server/SGDS.Server.Application"

echo "=== Migration UseCases -> Features ==="


cd "$(dirname "$0")/$PROJECT"


# Vérification
if [ ! -d "UseCases" ]; then
    echo "Le dossier UseCases n'existe pas."
    exit 1
fi


echo "Renommage du dossier..."

mv UseCases Features



echo "Mise à jour des namespaces..."

find Features -type f -name "*.cs" -exec sed -i \
's/UseCases/Features/g' {} +



echo "Mise à jour des références dans toute la solution..."

cd ../..

find . -type f \( -name "*.cs" -o -name "*.razor" \) -exec sed -i \
's/UseCases/Features/g' {} +



echo "Nettoyage..."

find . -type d \( -name "bin" -o -name "obj" \) -exec rm -rf {} +



echo "Migration terminée."

echo ""
echo "Nouvelle structure :"

tree Server/SGDS.Server.Application/Features -L 3
