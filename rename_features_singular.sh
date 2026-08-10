#!/bin/bash

echo "=== Renommage Features pluriel -> singulier ==="

FEATURES="Server/SGDS.Server.Application/Features"

cd "$FEATURES" || exit 1


rename_folder()
{
    OLD=$1
    NEW=$2

    if [ -d "$OLD" ]; then
        echo "Renommage : $OLD -> $NEW"
        mv "$OLD" "$NEW"
    else
        echo "Absent : $OLD"
    fi
}


rename_folder "Demandes" "Demande"

rename_folder "Demandeurs" "Demandeur"

rename_folder "Donneurs" "Donneur"

rename_folder "Dons" "DonDeSang"

rename_folder "Inscriptions" "Inscription"

rename_folder "Personnes" "Personne"


echo ""
echo "=== Mise à jour des namespaces ==="


cd ../../.. || exit 1


find Server/SGDS.Server.Application \
-type f \
-name "*.cs" \
-exec sed -i \
-e 's/Features\.Demandes/Features.Demande/g' \
-e 's/Features\.Demandeurs/Features.Demandeur/g' \
-e 's/Features\.Donneurs/Features.Donneur/g' \
-e 's/Features\.Dons/Features.DonDeSang/g' \
-e 's/Features\.Inscriptions/Features.Inscription/g' \
-e 's/Features\.Personnes/Features.Personne/g' \
{} \;


echo ""
echo "=== Mise à jour des références ==="


find . \
-type f \
-name "*.cs" \
-exec sed -i \
-e 's/Features\/Demandes/Features\/Demande/g' \
-e 's/Features\/Demandeurs/Features\/Demandeur/g' \
-e 's/Features\/Donneurs/Features\/Donneur/g' \
-e 's/Features\/Dons/Features\/DonDeSang/g' \
-e 's/Features\/Inscriptions/Features\/Inscription/g' \
-e 's/Features\/Personnes/Features\/Personne/g' \
{} \;


echo ""
echo "=== Nettoyage bin / obj ==="

find . \
-type d \( -name bin -o -name obj \) \
-prune -exec rm -rf {} +


echo ""
echo "=== Terminé ==="
