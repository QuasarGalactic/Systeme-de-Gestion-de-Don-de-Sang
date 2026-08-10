#!/bin/bash

FILE="Server/SGDS.Server.Infrastructure/Persistence/Repositories/DemandeRepository.cs"

echo "Correction position GetPagedAsync..."

python3 <<'PY'
from pathlib import Path

file = Path("Server/SGDS.Server.Infrastructure/Persistence/Repositories/DemandeRepository.cs")

text = file.read_text()

# Trouver la méthode déplacée
marker = "// Pagination avancée des demandes"

if marker not in text:
    print("Méthode GetPagedAsync introuvable")
    exit(1)

before, after = text.split(marker, 1)

# Retirer la dernière fermeture de classe avant la méthode
before = before.rstrip()

if before.endswith("}"):
    before = before[:-1].rstrip()

method = marker + after

# Ajouter la fermeture de classe finale
new_text = before + "\n\n" + method.rstrip() + "\n}\n"

file.write_text(new_text)

print("OK : GetPagedAsync replacé dans DemandeRepository")
PY


echo "Nettoyage..."
find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

echo "Build..."

dotnet build
