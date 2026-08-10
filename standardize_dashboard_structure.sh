#!/bin/bash

set -e

echo "=== Standardisation Dashboard SGDS ==="


APP_PATH="Server/SGDS.Server.Application"
DASHBOARD="$APP_PATH/Features/Dashboard"


if [ ! -d "$DASHBOARD" ]; then
    echo "Erreur : dossier Dashboard introuvable"
    exit 1
fi


echo "Création des modules Dashboard..."

mkdir -p "$DASHBOARD/Demande/Queries"
mkdir -p "$DASHBOARD/Donneur/Queries"
mkdir -p "$DASHBOARD/DonDeSang/Queries"
mkdir -p "$DASHBOARD/Stock/Queries"
mkdir -p "$DASHBOARD/CentrePrelevement/Queries"
mkdir -p "$DASHBOARD/Global/Queries"



echo "Déplacement Dashboard Demande..."

# Ancienne structure :
# Dashboard/Queries/GetDashboardDemandeQuery.cs

if [ -f "$DASHBOARD/Queries/GetDashboardDemandeQuery.cs" ]; then

    mv \
    "$DASHBOARD/Queries/GetDashboardDemandeQuery.cs" \
    "$DASHBOARD/Demande/Queries/"

fi


if [ -f "$DASHBOARD/Queries/GetDashboardDemandeQueryHandler.cs" ]; then

    mv \
    "$DASHBOARD/Queries/GetDashboardDemandeQueryHandler.cs" \
    "$DASHBOARD/Demande/Queries/"

fi



echo "Suppression ancienne structure Queries..."

if [ -d "$DASHBOARD/Queries" ]; then

    rmdir "$DASHBOARD/Queries" 2>/dev/null || true

fi



echo "Correction namespaces Dashboard..."

find "$DASHBOARD" -type f -name "*.cs" \
-exec sed -i \
's/Features\.Dashboard\.Queries/Features.Dashboard/g' {} \;


echo "Création fichiers placeholders..."

create_placeholder()
{
    FILE=$1

    if [ ! -f "$FILE" ]; then

cat > "$FILE" <<EOF
namespace SGDS.Server.Application.Features.Dashboard;

public sealed class PlaceholderDashboard
{

}
EOF

    fi
}



create_placeholder \
"$DASHBOARD/Donneur/Queries/.keep.cs"

create_placeholder \
"$DASHBOARD/DonDeSang/Queries/.keep.cs"

create_placeholder \
"$DASHBOARD/Stock/Queries/.keep.cs"

create_placeholder \
"$DASHBOARD/CentrePrelevement/Queries/.keep.cs"

create_placeholder \
"$DASHBOARD/Global/Queries/.keep.cs"



echo ""
echo "=== Structure Dashboard finale ==="

tree -L 4 "$DASHBOARD"


echo ""
echo "Migration Dashboard terminée."
