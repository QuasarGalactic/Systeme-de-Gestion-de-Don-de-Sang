#!/bin/bash

set -e

echo "=== Création DTOs Dashboard SGDS.Shared ==="


SHARED_PATH="Shared/SGDS.Shared"
DTO_PATH="$SHARED_PATH/DTOs/Dashboard"


if [ ! -d "$SHARED_PATH" ]; then
    echo "Erreur : SGDS.Shared introuvable"
    exit 1
fi


echo "Création des dossiers Dashboard DTO..."

mkdir -p "$DTO_PATH/Global"
mkdir -p "$DTO_PATH/Demande"
mkdir -p "$DTO_PATH/Donneur"
mkdir -p "$DTO_PATH/DonDeSang"
mkdir -p "$DTO_PATH/Stock"
mkdir -p "$DTO_PATH/CentrePrelevement"



create_dto()
{
    FILE=$1
    NAMESPACE=$2
    CLASS=$3


    if [ ! -f "$FILE" ]; then

cat > "$FILE" <<EOF
namespace $NAMESPACE;

public sealed class $CLASS
{

}
EOF

        echo "Créé : $FILE"

    else

        echo "Existe déjà : $FILE"

    fi
}



create_dto \
"$DTO_PATH/Global/DashboardGlobalDto.cs" \
"SGDS.Shared.DTOs.Dashboard.Global" \
"DashboardGlobalDto"



create_dto \
"$DTO_PATH/Demande/DashboardDemandeDto.cs" \
"SGDS.Shared.DTOs.Dashboard.Demande" \
"DashboardDemandeDto"



create_dto \
"$DTO_PATH/Donneur/DashboardDonneurDto.cs" \
"SGDS.Shared.DTOs.Dashboard.Donneur" \
"DashboardDonneurDto"



create_dto \
"$DTO_PATH/DonDeSang/DashboardDonDeSangDto.cs" \
"SGDS.Shared.DTOs.Dashboard.DonDeSang" \
"DashboardDonDeSangDto"



create_dto \
"$DTO_PATH/Stock/DashboardStockDto.cs" \
"SGDS.Shared.DTOs.Dashboard.Stock" \
"DashboardStockDto"



create_dto \
"$DTO_PATH/CentrePrelevement/DashboardCentrePrelevementDto.cs" \
"SGDS.Shared.DTOs.Dashboard.CentrePrelevement" \
"DashboardCentrePrelevementDto"



echo ""
echo "=== Structure DTO Dashboard ==="

tree -L 3 "$DTO_PATH"


echo ""
echo "Création terminée."
