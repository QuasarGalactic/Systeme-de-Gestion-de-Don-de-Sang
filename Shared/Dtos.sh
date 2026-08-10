
#!/bin/bash

ENTITIES=("Personne" "Demandeur" "Donneur" "DonDeSang")

# Création de l'arborescence des dossiers et des fichiers vides
for entity in "${ENTITIES[@]}"; do
    dir="SGDS.Shared/DTOs/$entity"
    mkdir -p "$dir"

    # Création des fichiers .cs de base
    touch "$dir/${entity}Dto.cs"
    touch "$dir/${entity}CreateDto.cs"
    touch "$dir/${entity}UpdateDto.cs"
    touch "$dir/${entity}PagedDto.cs"
    touch "$dir/${entity}QueryDto.cs"
done

echo "Structure des DTOs mise à jour avec succès !"
