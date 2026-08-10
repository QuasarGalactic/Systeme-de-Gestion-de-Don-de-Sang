#!/bin/bash

echo "=== Implémentation Repositories Dashboard SGDS ==="

BASE="Server/SGDS.Server.Infrastructure/Persistence/Repositories/Dashboard"

create_repository()
{
    MODULE=$1
    DTO=$2
    DTO_NAMESPACE=$3
    INTERFACE=$4

    FILE="$BASE/$MODULE/Dashboard${MODULE}Repository.cs"

    cat > "$FILE" <<EOF
using SGDS.Server.Application.Interfaces.Dashboard;
using SGDS.Shared.DTOs.Dashboard.$DTO_NAMESPACE;

namespace SGDS.Server.Infrastructure.Persistence.Repositories.Dashboard.$MODULE;

public class Dashboard${MODULE}Repository 
    : $INTERFACE
{
    public Task<$DTO> GetDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        var result = new $DTO();

        return Task.FromResult(result);
    }
}
EOF

    echo "Créé : $FILE"
}


create_repository \
"Global" \
"DashboardGlobalDto" \
"Global" \
"IDashboardGlobalRepository"


create_repository \
"Demande" \
"DashboardDemandeDto" \
"Demande" \
"IDashboardDemandeRepository"


create_repository \
"Donneur" \
"DashboardDonneurDto" \
"Donneur" \
"IDashboardDonneurRepository"


create_repository \
"DonDeSang" \
"DashboardDonDeSangDto" \
"DonDeSang" \
"IDashboardDonDeSangRepository"


create_repository \
"Stock" \
"DashboardStockDto" \
"Stock" \
"IDashboardStockRepository"


create_repository \
"CentrePrelevement" \
"DashboardCentrePrelevementDto" \
"CentrePrelevement" \
"IDashboardCentrePrelevementRepository"


echo ""
echo "=== Repositories Dashboard terminés ==="
