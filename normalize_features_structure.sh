#!/bin/bash

set -e

ROOT="Server/SGDS.Server.Application/Features"

echo "=== Normalisation Features Architecture ==="


# 1. Correction Dashboard

echo "Correction Dashboard..."

mkdir -p $ROOT/Dashboard/Queries

if [ -d "$ROOT/Dashboard/Queries/Demande" ]; then

    mv $ROOT/Dashboard/Queries/Demande/* \
       $ROOT/Dashboard/Queries/

    rmdir $ROOT/Dashboard/Queries/Demande

fi


# Renommage fichiers Dashboard

if [ -f "$ROOT/Dashboard/Queries/GetDemandeDashboardQuery.cs" ]; then

    mv \
    $ROOT/Dashboard/Queries/GetDemandeDashboardQuery.cs \
    $ROOT/Dashboard/Queries/GetDashboardQuery.cs

fi


if [ -f "$ROOT/Dashboard/Queries/GetDemandeDashboardQueryHandler.cs" ]; then

    mv \
    $ROOT/Dashboard/Queries/GetDemandeDashboardQueryHandler.cs \
    $ROOT/Dashboard/Queries/GetDashboardQueryHandler.cs

fi



# 2. Correction DonDeSang

echo "Correction DonDeSang..."

DON="$ROOT/DonDeSang/Commands/CreateDonDeSang"

if [ -f "$DON/CreateDonDesangCommand.cs" ]; then

    mv \
    "$DON/CreateDonDesangCommand.cs" \
    "$DON/CreateDonDeSangCommand.cs"

fi



# 3. Correction Inscription

echo "Correction Inscription..."

INS="$ROOT/Inscription/Commands/CreateInscription"

if [ -f "$INS/CreateInscriptionCommand.cs" ] && \
   [ ! -f "$INS/CreateInscriptionCommandHandler.cs" ]; then

cat > "$INS/CreateInscriptionCommandHandler.cs" <<EOF
namespace SGDS.Server.Application.Features.Inscription.Commands.CreateInscription;

using MediatR;

public sealed class CreateInscriptionCommandHandler
    : IRequestHandler<CreateInscriptionCommand, Guid>
{
    public async Task<Guid> Handle(
        CreateInscriptionCommand request,
        CancellationToken cancellationToken)
    {
        throw new NotImplementedException();
    }
}
EOF

fi



# 4. Nettoyage dossiers vides

find $ROOT -type d -empty -delete



# 5. Correction namespaces

echo "Correction namespaces..."

find $ROOT -name "*.cs" -type f \
-exec sed -i \
-e 's/Features\.Dashboard\.Queries\.Demande/Features.Dashboard.Queries/g' \
-e 's/GetDemandeDashboardQuery/GetDashboardQuery/g' \
-e 's/GetDemandeDashboard/GetDashboard/g' \
-e 's/CreateDonDesangCommand/CreateDonDeSangCommand/g' \
{} \;


echo ""
echo "=== Structure finale ==="

tree -L 4 $ROOT

echo ""
echo "Migration terminée."
