#!/bin/bash

set -e

FEATURES="Server/SGDS.Server.Application/Features"

echo "=== Normalisation Features SGDS ==="


echo "1. Dashboard..."

mkdir -p $FEATURES/Dashboard/Queries/Demande

mv \
$FEATURES/Dashboard/Queries/Demandes/GetDemandeDashboardQuery.cs \
$FEATURES/Dashboard/Queries/Demande/GetDashboardDemandeQuery.cs

mv \
$FEATURES/Dashboard/Queries/Demandes/GetDemandeDashboardQueryHandler.cs \
$FEATURES/Dashboard/Queries/Demande/GetDashboardDemandeQueryHandler.cs


rmdir $FEATURES/Dashboard/Queries/Demandes


echo "2. Demandeur handlers..."

mv \
$FEATURES/Demandeur/Commands/CreateDemandeur/CreateDemandeurHandler.cs \
$FEATURES/Demandeur/Commands/CreateDemandeur/CreateDemandeurCommandHandler.cs 2>/dev/null || true


mv \
$FEATURES/Demandeur/Commands/DeleteDemandeur/DeleteDemandeurHandler.cs \
$FEATURES/Demandeur/Commands/DeleteDemandeur/DeleteDemandeurCommandHandler.cs 2>/dev/null || true


mv \
$FEATURES/Demandeur/Commands/UpdateDemandeur/UpdateDemandeurHandler.cs \
$FEATURES/Demandeur/Commands/UpdateDemandeur/UpdateDemandeurCommandHandler.cs 2>/dev/null || true



echo "3. DonDeSang..."

mkdir -p $FEATURES/DonDeSang/Commands/CreateDonDeSang


mv \
$FEATURES/DonDeSang/Commands/CreateDonDesangCommand.cs \
$FEATURES/DonDeSang/Commands/CreateDonDeSang/


mv \
$FEATURES/DonDeSang/Commands/CreateDonDeSangCommandHandler.cs \
$FEATURES/DonDeSang/Commands/CreateDonDeSang/



echo "4. Inscription..."

mkdir -p $FEATURES/Inscription/Commands/CreateInscription


mv \
$FEATURES/Inscription/Commands/CreateInscriptionCommand.cs \
$FEATURES/Inscription/Commands/CreateInscription/


mv \
$FEATURES/Inscription/CreateInscriptionCommandValidator.cs \
$FEATURES/Inscription/Commands/CreateInscription/



echo "5. Nettoyage"

find . \
-type d \( -name bin -o -name obj \) \
-prune -exec rm -rf {} +


echo "=== Terminé ==="
