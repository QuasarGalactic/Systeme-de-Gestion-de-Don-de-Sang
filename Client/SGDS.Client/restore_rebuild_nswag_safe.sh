#!/bin/bash

echo "================================="
echo " RESTORE NSwag SAFE REBUILD"
echo "================================="

FILE="Services/Api/Generated/SGDSApiClient.cs"

if [ ! -f "$FILE" ]; then
    echo "Erreur: fichier NSwag introuvable"
    exit 1
fi


echo "[1] Recherche backups"

BACKUP=$(ls -t Services/Api/Generated/SGDSApiClient.cs.backup.* 2>/dev/null | head -1)


if [ -z "$BACKUP" ]; then
    echo "Aucun backup trouvé"
    exit 1
fi


echo "Backup choisi:"
echo "$BACKUP"


echo "[2] Restauration"

cp "$FILE" "$FILE.before_restore.$(date +%Y%m%d_%H%M%S)"

cp "$BACKUP" "$FILE"


echo "[3] Vérification structure C#"

head -80 "$FILE"


echo "[4] Nettoyage"

rm -rf bin obj

dotnet clean


echo "[5] Build"

dotnet build


echo "================================="
echo " FIN RESTAURATION"
echo "================================="
