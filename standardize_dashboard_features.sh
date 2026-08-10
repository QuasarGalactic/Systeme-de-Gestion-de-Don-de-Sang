#!/bin/bash

set -e

echo "=== Standardisation Dashboard Features SGDS ==="


BASE="Server/SGDS.Server.Application/Features/Dashboard"


echo "Création des modules Dashboard..."

mkdir -p \
$BASE/Global/Queries \
$BASE/Demande/Queries \
$BASE/Donneur/Queries \
$BASE/DonDeSang/Queries \
$BASE/Stock/Queries \
$BASE/CentrePrelevement/Queries



echo "Déplacement ancien Dashboard Demande..."

OLD="$BASE/Queries/Demande"

if [ -d "$OLD" ]; then

    mv $OLD/GetDashboardDemande* \
    $BASE/Demande/Queries/

fi


echo "Suppression ancienne structure..."

rm -rf $BASE/Queries



echo "Création Queries standards..."


create_query()
{
MODULE=$1
DTO=$2

DIR="$BASE/$MODULE/Queries"

cat > $DIR/GetDashboard${MODULE}Query.cs <<EOF
namespace SGDS.Server.Application.Features.Dashboard.$MODULE.Queries;

using MediatR;
using SGDS.Shared.DTOs.Dashboard.$MODULE;


public sealed record GetDashboard${MODULE}Query
    : IRequest<Dashboard${MODULE}Dto>;

EOF


cat > $DIR/GetDashboard${MODULE}QueryHandler.cs <<EOF
namespace SGDS.Server.Application.Features.Dashboard.$MODULE.Queries;

using MediatR;
using SGDS.Shared.DTOs.Dashboard.$MODULE;


public sealed class GetDashboard${MODULE}QueryHandler
    : IRequestHandler<GetDashboard${MODULE}Query, Dashboard${MODULE}Dto>
{

    public async Task<Dashboard${MODULE}Dto> Handle(
        GetDashboard${MODULE}Query request,
        CancellationToken cancellationToken)
    {

        // TODO:
        // Ajouter repository métier

        return new Dashboard${MODULE}Dto();

    }

}

EOF

}



create_query "Global" "DashboardGlobalDto"
create_query "Demande" "DashboardDemandeDto"
create_query "Donneur" "DashboardDonneurDto"
create_query "DonDeSang" "DashboardDonDeSangDto"
create_query "Stock" "DashboardStockDto"
create_query "CentrePrelevement" "DashboardCentrePrelevementDto"



echo "Correction namespaces existants..."

find Server/SGDS.Server.Application \
-type f \
-name "*.cs" \
-exec sed -i \
's/UseCases\.Dashboard/Features.Dashboard/g' {} \;



echo ""
echo "=== Structure Dashboard finale ==="

tree -L 4 $BASE


echo ""
echo "Migration Dashboard terminée."
