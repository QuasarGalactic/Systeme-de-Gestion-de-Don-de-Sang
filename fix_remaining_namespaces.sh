#!/bin/bash

ROOT="$HOME/All_.NET_Projects/SGDS"

echo "Correction des derniers namespaces SGDS.Shared.DTOs..."

# Correction Rendez-Vous
find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.DTOs\.Rendez-Vous/SGDS.Shared.Features.RendezVous.DTOs/g' {} +


# Correction Dashboard
find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.DTOs\.Dashboard/SGDS.Shared.Features.Dashboard.DTOs/g' {} +


echo "Correction terminée."

echo ""
echo "Vérification des anciens namespaces restants :"

grep -R "SGDS.Shared.DTOs" "$ROOT/Server" || echo "Aucun ancien namespace trouvé."
