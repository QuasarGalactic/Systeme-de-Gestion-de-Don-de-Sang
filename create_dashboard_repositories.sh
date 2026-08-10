#!/bin/bash

echo "=== Création Repositories Dashboard SGDS ==="

BASE="Server/SGDS.Server.Infrastructure/Persistence/Repositories/Dashboard"


create_repo()
{
MODULE=$1
INTERFACE=$2

FILE="$BASE/$MODULE/${INTERFACE}Repository.cs"

cat > $FILE <<EOF
namespace SGDS.Server.Infrastructure.Persistence.Repositories.Dashboard.$MODULE;

using SGDS.Server.Application.Interfaces.Dashboard;


public class ${INTERFACE}Repository 
    : I${INTERFACE}Repository
{

    private readonly ApplicationDbContext _context;


    public ${INTERFACE}Repository(
        ApplicationDbContext context)
    {
        _context = context;
    }


}
EOF

echo "Créé : $FILE"

}


create_repo Global DashboardGlobal
create_repo Demande DashboardDemande
create_repo Donneur DashboardDonneur
create_repo DonDeSang DashboardDonDeSang
create_repo Stock DashboardStock
create_repo CentrePrelevement DashboardCentrePrelevement


echo ""
echo "=== Repositories Dashboard créés ==="

find $BASE -name "*.cs"
