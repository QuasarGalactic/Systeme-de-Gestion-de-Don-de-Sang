#!/bin/bash

echo "Vérification des fichiers utilisant PagedResult..."

grep -Rl "PagedResult" Server/SGDS.Server.Application --include="*.cs" | while read file
do
    if grep -q "using SGDS.Shared.Features.Common.Responses;" "$file"; then
        echo "OK : $file"
    else
        echo "MANQUANT : $file"
    fi
done

echo "Vérification terminée."
