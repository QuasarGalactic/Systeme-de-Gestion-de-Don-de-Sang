#!/bin/bash

set -e

cd ~/All_.NET_Projects/SGDS

FILE="Server/SGDS.Server.Application/Features/Demandeur/Queries/GetAllDemandeur/GetAllDemandeurQueryHandler.cs"

echo "Correction GetAllDemandeurQueryHandler..."

sed -i 's/demandeur\.Id/d.Id/g' "$FILE"
sed -i 's/demandeur\.Nom/d.Nom/g' "$FILE"

echo "OK correction variable LINQ"

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

dotnet build
