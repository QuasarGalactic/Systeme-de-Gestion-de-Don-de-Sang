#!/bin/bash

echo "================================="
echo " FIX NSwag Missing Requests"
echo " Client uniquement"
echo "================================="

FILE="Services/Api/Generated/SGDSApiClient.cs"

cp $FILE ${FILE}.before_fix


python3 <<'PY'

from pathlib import Path

p = Path("Services/Api/Generated/SGDSApiClient.cs")

text = p.read_text()

replacements = {

"CreateDemandeurRequest":"DemandeurDto",
"UpdateDemandeurRequest":"DemandeurDto",

"CreatePersonneRequest":"PersonneDto",
"UpdatePersonneRequest":"PersonneDto"

}

for old,new in replacements.items():
    text=text.replace(old,new)


p.write_text(text)

PY


echo "[1] Nettoyage"

rm -rf bin obj


echo "[2] Build"

dotnet build


echo "================================="
echo " FIN"
echo "================================="
