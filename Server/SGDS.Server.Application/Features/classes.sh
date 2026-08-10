#!/bin/bash

ROOT="Server/SGDS.Server.Application/Features"

FEATURES=(
CroixRougeHaitienne
CentrePrelevement
Stock
PocheDeSang
DonDeSang
DemandeDeSang
Partenaire
Personne
Organisation
Donneur
Demandeur
Receveur
Beneficiaire
Inscription
PlanificationRendezVous
RendezVous
Notification
Utilisateur
Role
Permission
Audit
)

for FEATURE in "${FEATURES[@]}"
do

mkdir -p "$ROOT/$FEATURE/Commands/${FEATURE}Command"
mkdir -p "$ROOT/$FEATURE/Commands/${FEATURE}CommandHandler"

mkdir -p "$ROOT/$FEATURE/Queries/${FEATURE}Query"
mkdir -p "$ROOT/$FEATURE/Queries/${FEATURE}QueryHandler"

mkdir -p "$ROOT/$FEATURE/Validators"
mkdir -p "$ROOT/$FEATURE/Mappings"
mkdir -p "$ROOT/$FEATURE/Services"

touch "$ROOT/$FEATURE/Commands/${FEATURE}Command/${FEATURE}Commands.cs"

touch "$ROOT/$FEATURE/Commands/${FEATURE}CommandHandler/${FEATURE}CommandHandler.cs"

touch "$ROOT/$FEATURE/Queries/${FEATURE}Query/${FEATURE}Query.cs"

touch "$ROOT/$FEATURE/Queries/${FEATURE}QueryHandler/${FEATURE}QueryHandler.cs"

done

echo "Structure créée avec succès."
