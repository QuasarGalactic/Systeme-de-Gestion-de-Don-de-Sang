#!/bin/bash

set -e

echo "=== Normalisation Dashboard DTOs ==="

BASE="Shared/SGDS.Shared/DTOs/Dashboard"


echo "Création des dossiers..."

mkdir -p "$BASE/Global"
mkdir -p "$BASE/Demande"


echo "Déplacement DTO statistiques..."

if [ -f "$BASE/GroupeSanguinStatDto.cs" ]; then
    mv "$BASE/GroupeSanguinStatDto.cs" \
    "$BASE/Global/"
fi


if [ -f "$BASE/EvolutionMensuelleDto.cs" ]; then
    mv "$BASE/EvolutionMensuelleDto.cs" \
    "$BASE/Global/"
fi


echo "Déplacement DTO Demande..."

if [ -f "$BASE/DerniereDemandeDto.cs" ]; then
    mv "$BASE/DerniereDemandeDto.cs" \
    "$BASE/Demande/"
fi


echo "Suppression ancien DashboardDto..."

if [ -f "$BASE/DashboardDto.cs" ]; then
    rm "$BASE/DashboardDto.cs"
fi


echo "Correction namespaces..."

find "$BASE" -name "*.cs" -type f | while read file
do

sed -i \
's/namespace SGDS.Shared.DTOs.Dashboard;/namespace SGDS.Shared.DTOs.Dashboard.Global;/' \
"$file"

done


echo ""
echo "=== Nouvelle structure ==="

tree -L 3 "$BASE"


echo ""
echo "Normalisation terminée."
