#!/bin/bash

echo "=== Correction PagedResult Application ==="

FILES=$(grep -rl "using SGDS.Shared.Features.Common.Responses;" \
Server/SGDS.Server.Application --include="*.cs")

for file in $FILES
do
    echo "Correction : $file"

    sed -i \
    's/using SGDS.Shared.Features.Common.Responses;/using SGDS.Server.Domain.Common.Models;/' \
    "$file"
done


echo "Nettoyage..."

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

echo "=== Terminé ==="
