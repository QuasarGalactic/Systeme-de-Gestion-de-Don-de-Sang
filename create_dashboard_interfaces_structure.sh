#!/bin/bash

echo "=== Création Interfaces Dashboard SGDS ==="

BASE="Server/SGDS.Server.Application/Interfaces/Dashboard"

mkdir -p "$BASE"

create_interface()
{
    FILE=$1
    NAME=$2

    cat > "$BASE/$FILE" <<EOF
namespace SGDS.Server.Application.Interfaces.Dashboard;

public interface $NAME
{

}
EOF

    echo "Créé : $BASE/$FILE"
}


create_interface "IDashboardGlobalRepository.cs" \
"IDashboardGlobalRepository"

create_interface "IDashboardDemandeRepository.cs" \
"IDashboardDemandeRepository"

create_interface "IDashboardDonneurRepository.cs" \
"IDashboardDonneurRepository"

create_interface "IDashboardDonDeSangRepository.cs" \
"IDashboardDonDeSangRepository"

create_interface "IDashboardStockRepository.cs" \
"IDashboardStockRepository"

create_interface "IDashboardCentrePrelevementRepository.cs" \
"IDashboardCentrePrelevementRepository"


echo ""
echo "=== Structure Interfaces Dashboard ==="

tree "$BASE"

echo ""
echo "Création terminée."
