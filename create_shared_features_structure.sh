#!/bin/bash

ROOT="$HOME/All_.NET_Projects/SGDS/Shared/SGDS.Shared/Features"

echo "Création de la structure Features Shared..."

mkdir -p "$ROOT/Common/Responses"
mkdir -p "$ROOT/Personne/DTOs"
mkdir -p "$ROOT/Donneur/DTOs"
mkdir -p "$ROOT/Demandeur/DTOs"
mkdir -p "$ROOT/DonDeSang/DTOs"
mkdir -p "$ROOT/RendezVous/DTOs"
mkdir -p "$ROOT/Dashboard/DTOs"

echo "Structure créée."

tree "$ROOT" -L 3
