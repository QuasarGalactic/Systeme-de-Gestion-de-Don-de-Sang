#!/bin/bash

set -e

echo "=== Migration Demande PagedResult -> PagedDemandeResponse ==="

ROOT=$(pwd)

echo "1) Correction Shared..."

mkdir -p Shared/SGDS.Shared/Features/Demande/Responses

cat > Shared/SGDS.Shared/Features/Demande/Responses/PagedDemandeResponse.cs <<'EOF'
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


echo "2) Correction GetAllDemandeQuery..."

sed -i 's/IRequest<PagedResult<DemandeDto>>/IRequest<PagedDemandeResponse>/g' \
Server/SGDS.Server.Application/Features/Demande/Queries/GetAllDemande/GetAllDemandeQuery.cs


sed -i 's/IRequestHandler<GetAllDemandeQuery, PagedResult<DemandeDto>>/IRequestHandler<GetAllDemandeQuery, PagedDemandeResponse>/g' \
Server/SGDS.Server.Application/Features/Demande/Queries/GetAllDemande/GetAllDemandeQueryHandler.cs


echo "3) Correction Handler..."

sed -i 's/PagedResult<DemandeDto>/PagedDemandeResponse/g' \
Server/SGDS.Server.Application/Features/Demande/Queries/GetAllDemande/GetAllDemandeQueryHandler.cs


sed -i 's/new PagedDemandeResponse(/new PagedDemandeResponse(/g' \
Server/SGDS.Server.Application/Features/Demande/Queries/GetAllDemande/GetAllDemandeQueryHandler.cs


echo "4) Ajout namespace Responses..."

grep -q "Features.Demande.Responses" \
Server/SGDS.Server.Application/Features/Demande/Queries/GetAllDemande/GetAllDemandeQuery.cs \
|| sed -i '/using SGDS.Shared.Features.Demande.DTOs;/a using SGDS.Shared.Features.Demande.Responses;' \
Server/SGDS.Server.Application/Features/Demande/Queries/GetAllDemande/GetAllDemandeQuery.cs


grep -q "Features.Demande.Responses" \
Server/SGDS.Server.Application/Features/Demande/Queries/GetAllDemande/GetAllDemandeQueryHandler.cs \
|| sed -i '/using SGDS.Shared.Features.Demande.DTOs;/a using SGDS.Shared.Features.Demande.Responses;' \
Server/SGDS.Server.Application/Features/Demande/Queries/GetAllDemande/GetAllDemandeQueryHandler.cs



echo "5) Correction Controller..."

sed -i '/using SGDS.Shared.Features.Common.Responses;/d' \
Server/SGDS.Server.API/Controllers/DemandeController.cs


sed -i 's/PagedResult<DemandeDto>/PagedDemandeResponse/g' \
Server/SGDS.Server.API/Controllers/DemandeController.cs


echo "6) Suppression références NSwag anciennes..."

rm -f Client/SGDS.Client/Services/Api/Generated/SGDSApiClient.cs


echo "7) Nettoyage..."

find . -type d \( -name bin -o -name obj \) -exec rm -rf {} +


echo ""
echo "=== Migration terminée ==="
echo ""
echo "Maintenant :"
echo ""
echo "Terminal 1:"
echo "cd Server/SGDS.Server.API"
echo "dotnet run"
echo ""
echo "Terminal 2:"
echo "cd Client/SGDS.Client"
echo "nswag run nswag.json"
echo ""
echo "Puis:"
echo "dotnet build"
