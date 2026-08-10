#!/bin/bash

echo "================================"
echo " FIX CLIENT CONTRACT NSwag"
echo "================================"

CLIENT=~/All_.NET_Projects/SGDS/Client/SGDS.Client

cd $CLIENT || exit

FILE="Services/Api/Generated/SGDSApiClient.cs"

echo "[1] Backup NSwag"

cp $FILE ${FILE}.backup


echo "[2] Correction doublons using"

python3 <<'PY'
from pathlib import Path

p = Path("Services/Api/Generated/SGDSApiClient.cs")

text = p.read_text()

lines = text.splitlines()

seen=set()
result=[]

for l in lines:
    if l.startswith("using "):
        if l in seen:
            continue
        seen.add(l)
    result.append(l)

p.write_text("\n".join(result))
PY


echo "[3] Recherche types inconnus"

grep -n "CreateDemandeurRequest\|UpdateDemandeurRequest\|CreatePersonneRequest\|UpdatePersonneRequest" $FILE


echo "[4] Build Client"

rm -rf bin obj

dotnet build

echo "================================"
echo " FIN"
echo "================================"
