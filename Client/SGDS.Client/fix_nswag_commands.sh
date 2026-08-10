#!/bin/bash

echo "================================="
echo " Correction NSwag Commands Client"
echo "================================="


FILE="Services/Api/Generated/SGDSApiClient.cs"


echo "[1] Suppression anciens using incorrects"

sed -i '/SGDS.Shared.Features.Demandeur.Requests/d' $FILE
sed -i '/SGDS.Shared.Features.Personne.Requests/d' $FILE


echo "[2] Remplacement Commands par Requests"


sed -i 's/CreateDemandeCommand/CreateDemandeRequest/g' $FILE
sed -i 's/UpdateDemandeCommand/UpdateDemandeRequest/g' $FILE

sed -i 's/CreateDemandeurCommand/CreateDemandeurRequest/g' $FILE
sed -i 's/UpdateDemandeurCommand/UpdateDemandeurRequest/g' $FILE

sed -i 's/CreatePersonneCommand/CreatePersonneRequest/g' $FILE
sed -i 's/UpdatePersonneCommand/UpdatePersonneRequest/g' $FILE


echo "[3] Ajout using Requests"


sed -i '/using SGDS.Shared.Features.Demande.DTOs;/a\
    using SGDS.Shared.Features.Demande.Requests;' $FILE


echo "[4] Nettoyage"

rm -rf bin obj


echo "[5] Build"

dotnet build
