#!/bin/bash

set -e

FILE="Services/Api/Generated/SGDSApiClient.cs"

echo "================================="
echo " FIX NSwag CLASS STRUCTURE"
echo "================================="

if [ ! -f "$FILE" ]; then
    echo "Erreur: fichier introuvable"
    exit 1
fi


echo "[1] Backup sécurité"

cp "$FILE" \
"$FILE.before_class_fix.$(date +%Y%m%d_%H%M%S)"


echo "[2] Recherche classe cassée"

grep -n "public partial class SGDSApiClient" "$FILE"


echo "[3] Correction ouverture classe"

python3 <<'PY'

from pathlib import Path

file = Path("Services/Api/Generated/SGDSApiClient.cs")

text = file.read_text()


old = """public partial class SGDSApiClient : ISGDSApiClient
        #pragma warning disable 8618"""

new = """public partial class SGDSApiClient : ISGDSApiClient
    {
        #pragma warning disable 8618"""


if old in text:
    text=text.replace(old,new)
    print("Correction appliquée")
else:
    print("Pattern non trouvé")


file.write_text(text)

PY


echo "[4] Vérification"

sed -n '60,100p' "$FILE"


echo "[5] Build"

dotnet build

echo "================================="
echo " FIN FIX"
echo "================================="
