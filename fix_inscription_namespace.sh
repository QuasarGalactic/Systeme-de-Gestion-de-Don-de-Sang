#!/bin/bash

echo "=== Correction namespace Inscription ==="

BASE="Server/SGDS.Server.Application/Features/Inscription/Commands/CreateInscription"

find "$BASE" -name "*.cs" -exec sed -i \
's/SGDS\.Server\.Application\.Features\.Inscriptions\.Commands/SGDS.Server.Application.Features.Inscription.Commands.CreateInscription/g' {} \;

find "$BASE" -name "*.cs" -exec sed -i \
's/SGDS\.Server\.Application\.Features\.Inscription\.Commands;/SGDS.Server.Application.Features.Inscription.Commands.CreateInscription;/g' {} \;


echo "Namespaces corrigés."

grep -R "namespace" "$BASE" -n
