#!/bin/bash

set -e

cd ~/All_.NET_Projects/SGDS

echo "Correction finale DTO..."

# Correction propriété CIN
sed -i 's/personne.CIN/personne.Cin/g' \
Server/SGDS.Server.Application/Mappers/PersonneMappingExtensions.cs

echo "OK Personne CIN"

# Affichage du fichier restant
echo "Veuillez vérifier GetAllDemandeurQueryHandler.cs"

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

dotnet build
