#!/bin/bash

ROOT="$HOME/All_.NET_Projects/SGDS"

echo "Correction des erreurs de namespaces..."

# Correction DTOsur -> Demandeur.DTOs
find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.Features\.Demande\.DTOsur/SGDS.Shared.Features.Demandeur.DTOs/g' {} +

echo "Correction terminée."

echo ""
echo "Vérification DTOsur restant :"

grep -R "DTOsur" "$ROOT/Server" || echo "Aucun DTOsur trouvé."
