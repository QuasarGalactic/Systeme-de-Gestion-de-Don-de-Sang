#!/bin/bash

echo "=== Correction des caractères \\n dans Demande ==="

find Server/SGDS.Server.Application/Features/Demande \
-name "*.cs" \
-exec sed -i 's/\\n//g' {} +

echo "=== Vérification ==="

grep -R "\\\\n" Server/SGDS.Server.Application/Features/Demande --include="*.cs"

echo "=== Terminé ==="
