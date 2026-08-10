#!/bin/bash

FILE="Services/Api/Generated/SGDSApiClient.cs"

echo "Nettoyage using doublons NSwag"

awk '!seen[$0]++' "$FILE" > "$FILE.tmp"

mv "$FILE.tmp" "$FILE"

echo "Terminé"
