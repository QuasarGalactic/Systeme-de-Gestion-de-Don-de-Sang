#!/bin/bash

set -e

ROOT=$(pwd)

echo "=== Correction PagedDemandeResponse SGDS ==="

# ---------------------------------------------------
# 1. Vérification fichier Response
# ---------------------------------------------------

RESPONSE="Shared/SGDS.Shared/Features/Demande/Responses/PagedDemandeResponse.cs"

if [ ! -f "$RESPONSE" ]; then
    echo "Création de $RESPONSE"

    mkdir -p "$(dirname "$RESPONSE")"

cat > "$RESPONSE" <<'EOF'
namespace SGDS.Shared.Features.Demande.Responses;

using SGDS.Shared.Features.Demande.DTOs;

public sealed record PagedDemandeResponse(
    IReadOnlyList<DemandeDto> Items,
    int TotalCount,
    int PageNumber,
    int PageSize
)
{
    public int TotalPages =>
        (int)Math.Ceiling(TotalCount / (double)PageSize);

    public bool HasPreviousPage =>
        PageNumber > 1;

    public bool HasNextPage =>
        PageNumber < TotalPages;
}
EOF

fi


# ---------------------------------------------------
# 2. Corriger GetAllDemandeQuery
# ---------------------------------------------------

echo "Correction Queries Demande..."

grep -rl "PagedResult<DemandeDto>" Server/SGDS.Server.Application/Features/Demande \
| while read file
do
    sed -i \
    's/PagedResult<DemandeDto>/PagedDemandeResponse/g' \
    "$file"

    sed -i \
    '/using SGDS.Shared.Features.Common.Responses;/d' \
    "$file"

    grep -q "SGDS.Shared.Features.Demande.Responses" "$file" || \
    sed -i '/namespace/a\\\nusing SGDS.Shared.Features.Demande.Responses;' "$file"

done


# ---------------------------------------------------
# 3. Corriger Controller Demande
# ---------------------------------------------------

CONTROLLER="Server/SGDS.Server.API/Controllers/DemandeController.cs"

if [ -f "$CONTROLLER" ]; then

echo "Correction Controller..."

sed -i \
's/PagedResult<DemandeDto>/PagedDemandeResponse/g' \
"$CONTROLLER"

sed -i \
'/using SGDS.Shared.Features.Common.Responses;/d' \
"$CONTROLLER"

fi


# ---------------------------------------------------
# 4. Supprimer anciens mappings NSwag
# ---------------------------------------------------

if [ -f "Client/SGDS.Client/nswag.json" ]; then

echo "Nettoyage NSwag..."

sed -i '/typeNameMappings/,/}/d' \
Client/SGDS.Client/nswag.json

fi


# ---------------------------------------------------
# 5. Régénération client
# ---------------------------------------------------

CLIENT="Client/SGDS.Client"

if [ -d "$CLIENT" ]; then

cd "$CLIENT"

rm -f Services/Api/Generated/SGDSApiClient.cs

echo "Démarrage API nécessaire pour NSwag"

fi


# ---------------------------------------------------
# 6. Nettoyage solution
# ---------------------------------------------------

cd "$ROOT"

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +

echo "=== Nettoyage terminé ==="

echo ""
echo "Étapes suivantes :"
echo "1) Démarrer API :"
echo "   cd Server/SGDS.Server.API && dotnet run"
echo ""
echo "2) Dans un autre terminal :"
echo "   cd Client/SGDS.Client"
echo "   nswag run nswag.json"
echo ""
echo "3) Build :"
echo "   dotnet build"
