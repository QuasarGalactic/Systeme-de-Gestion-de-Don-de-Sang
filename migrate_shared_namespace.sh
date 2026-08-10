#!/bin/bash

ROOT="$HOME/All_.NET_Projects/SGDS"

echo "Migration des namespaces SGDS.Shared..."

# DTOs
find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.DTOs\.Common/SGDS.Shared.Common.Responses/g' {} +

find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.DTOs\.Demande/SGDS.Shared.Features.Demande.DTOs/g' {} +

find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.DTOs\.Demandeur/SGDS.Shared.Features.Demandeur.DTOs/g' {} +

find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.DTOs\.Donneur/SGDS.Shared.Features.Donneur.DTOs/g' {} +

find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.DTOs\.DonDeSang/SGDS.Shared.Features.DonDeSang.DTOs/g' {} +

find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.DTOs\.RendezVous/SGDS.Shared.Features.RendezVous.DTOs/g' {} +

find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
's/SGDS\.Shared\.DTOs\.Personne/SGDS.Shared.Features.Personne.DTOs/g' {} +


# Ancien DTO racine
find "$ROOT/Server" -name "*.cs" -type f -exec sed -i \
'/using SGDS\.Shared\.DTOs;/d' {} +


echo "Migration terminée."
