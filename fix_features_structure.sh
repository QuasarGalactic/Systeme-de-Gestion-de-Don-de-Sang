#!/bin/bash

set -e

APP="Server/SGDS.Server.Application"

echo "=== Correction structure Features ==="


cd $APP


echo "Création des dossiers standards..."

mkdir -p Features/Demandes
mkdir -p Features/Demandeurs
mkdir -p Features/Donneurs
mkdir -p Features/Dons
mkdir -p Features/RendezVous
mkdir -p Features/Inscriptions
mkdir -p Features/Dashboard/Demandes


echo "Déplacement Demande..."

if [ -d Features/Demande ]; then

mv Features/Demande/* Features/Demandes/

rmdir Features/Demande

fi



echo "Déplacement Demandeur..."

if [ -d Features/Demandeur ]; then

mv Features/Demandeur/* Features/Demandeurs/

rmdir Features/Demandeur

fi



echo "Déplacement DonDeSang..."

if [ -d Features/DonDeSang ]; then

mv Features/DonDeSang/* Features/Dons/

rmdir Features/DonDeSang

fi



echo "Déplacement Donneur..."

if [ -d Features/Donneur ]; then

mv Features/Donneur/* Features/Donneurs/

rmdir Features/Donneur

fi



echo "Déplacement Dashboard..."

if [ -d Features/DemandeDashboard ]; then

mv Features/DemandeDashboard/* Features/Dashboard/Demandes/

rmdir Features/DemandeDashboard

fi



echo "Déplacement Inscription..."

if [ -d Features/Inscription ]; then

mv Features/Inscription/* Features/Inscriptions/

rmdir Features/Inscription

fi



echo "Déplacement Personne..."

if [ -d Features/Personne ]; then

mkdir -p Features/Personnes

mv Features/Personne/* Features/Personnes/

rmdir Features/Personne

fi



echo "Correction namespaces..."

find . -type f -name "*.cs" -exec sed -i \
-e 's/Features\.Demande/Features.Demandes/g' \
-e 's/Features\.Demandeur/Features.Demandeurs/g' \
-e 's/Features\.Donneur/Features.Donneurs/g' \
-e 's/Features\.DonDeSang/Features.Dons/g' \
-e 's/Features\.Inscription/Features.Inscriptions/g' \
-e 's/Features\.DemandeDashboard/Features.Dashboard.Demandes/g' \
{} \;



echo "Nettoyage..."

cd ../../..

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +


echo ""
echo "Migration terminée."
echo ""

tree -L 4 Server/SGDS.Server.Application/Features
