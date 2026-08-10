#!/bin/bash

ROOT="Server/SGDS.Server.Application"

echo "Correction des imports PagedResult..."

FILES=$(grep -rl "PagedResult" "$ROOT" --include="*.cs")

for file in $FILES
do
    if grep -q "using SGDS.Shared.Features.Common;" "$file"
    then
        sed -i \
        's/using SGDS.Shared.Features.Common;/using SGDS.Shared.Features.Common.Responses;/' \
        "$file"
    fi
done

echo "Terminé."
