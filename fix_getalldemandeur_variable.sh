#!/bin/bash

echo "Correction variable GetAllDemandeur..."

FILE="Server/SGDS.Server.Application/Features/Demandeur/Queries/GetAllDemandeur/GetAllDemandeurQueryHandler.cs"

sed -i 's/Nom: demandeur\.Partenaire\.Designation/Nom: d.Partenaire.Designation/' "$FILE"

echo "OK : GetAllDemandeurQueryHandler.cs"

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

echo "Build..."

dotnet restore
dotnet build
