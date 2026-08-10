#!/bin/bash

BASE="Shared/SGDS.Shared/Features"

echo "Création des DTO Shared..."

mkdir -p $BASE/Personne/DTOs
mkdir -p $BASE/Donneur/DTOs
mkdir -p $BASE/Demandeur/DTOs
mkdir -p $BASE/DonDeSang/DTOs
mkdir -p $BASE/RendezVous/DTOs
mkdir -p $BASE/Dashboard/DTOs


cat > $BASE/Personne/DTOs/PersonneDto.cs <<'EOF'
namespace SGDS.Shared.Features.Personne.DTOs;

public record PersonneDto
(
    Guid Id,
    string Nom,
    string Prenom,
    string? CIN
);
EOF


cat > $BASE/Donneur/DTOs/DonneurDto.cs <<'EOF'
namespace SGDS.Shared.Features.Donneur.DTOs;

public record DonneurDto
(
    Guid Id,
    string Nom,
    string GroupeSanguin
);
EOF


cat > $BASE/Demandeur/DTOs/DemandeurDto.cs <<'EOF'
namespace SGDS.Shared.Features.Demandeur.DTOs;

public record DemandeurDto
(
    Guid Id,
    string Nom
);
EOF


cat > $BASE/DonDeSang/DTOs/DonDeSangDto.cs <<'EOF'
namespace SGDS.Shared.Features.DonDeSang.DTOs;

public record DonDeSangDto
(
    Guid Id,
    DateTime DateDon,
    string GroupeSanguin
);
EOF


cat > $BASE/RendezVous/DTOs/RendezVousDto.cs <<'EOF'
namespace SGDS.Shared.Features.RendezVous.DTOs;

public record RendezVousDto
(
    Guid Id,
    DateTime DateRendezVous
);
EOF


cat > $BASE/Dashboard/DTOs/DashboardDto.cs <<'EOF'
namespace SGDS.Shared.Features.Dashboard.DTOs;

public record DashboardDto
(
    int TotalDonneurs,
    int TotalDemandes
);
EOF


echo "DTO créés avec succès."
