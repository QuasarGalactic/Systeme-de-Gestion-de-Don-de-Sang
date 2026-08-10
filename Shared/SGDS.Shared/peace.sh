#!/bin/bash

# Configuration du dossier racine pour les Features dans Shared
BASE_DIR="SGDS.Shared/Features"

echo "🚀 Génération des DTOs et Requests parfaitement alignés avec le Domaine Donation..."

# Fonction pour créer un fichier avec du contenu
create_file() {
    local filepath=$1
    local content=$2
    mkdir -p "$(dirname "$filepath")"
    echo "$content" > "$filepath"
    echo "  [+] Créé : $filepath"
}

# ==========================================
# 1. DON DE SANG
# ==========================================
echo "📦 Génération : DonDeSang"

create_file "$BASE_DIR/DonDeSang/DTOs/DonDeSangDto.cs" \
'namespace SGDS.Shared.Features.DonDeSang.DTOs;

using SGDS.Shared.ValueObjects;

public class DonDeSangDto
{
    public Guid Id { get; set; }
    public Guid DonneurId { get; set; }
    public Guid CentrePrelevementId { get; set; }
    public decimal QuantitePreleveeMl { get; set; }
    public DateTime DateDon { get; set; }
    public StatutDonDeSang Statut { get; set; } = StatutDonDeSang.EnCours;
    public DateTime DateCreation { get; set; }
}'

create_file "$BASE_DIR/DonDeSang/Requests/CreateDonDeSangRequest.cs" \
'namespace SGDS.Shared.Features.DonDeSang.Requests;

public class CreateDonDeSangRequest
{
    public Guid DonneurId { get; set; }
    public Guid CentrePrelevementId { get; set; }
    public decimal QuantitePreleveeMl { get; set; }
    public DateTime DateDon { get; set; } = DateTime.UtcNow;
}'

create_file "$BASE_DIR/DonDeSang/Requests/UpdateDonDeSangStatutRequest.cs" \
'namespace SGDS.Shared.Features.DonDeSang.Requests;

using SGDS.Shared.ValueObjects;

public class UpdateDonDeSangStatutRequest
{
    public StatutDonDeSang Statut { get; set; } = StatutDonDeSang.EnCours;
}'

# ==========================================
# 2. POCHE DE SANG
# ==========================================
echo "📦 Génération : PocheSang"

create_file "$BASE_DIR/PocheSang/DTOs/PocheSangDto.cs" \
'namespace SGDS.Shared.Features.PocheSang.DTOs;

using SGDS.Shared.Features.ProduitSanguin.DTOs;
using SGDS.Shared.ValueObjects;

public class PocheSangDto
{
    public Guid Id { get; set; }
    public Guid DonDeSangId { get; set; }
    public string NumeroPoche { get; set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public StatutPoche Statut { get; set; } = StatutPoche.EnStock;
    public DateTime DateCreation { get; set; }
    public List<ProduitSanguinDto> ProduitsSanguins { get; set; } = new();
}'

create_file "$BASE_DIR/PocheSang/Requests/CreatePocheSangRequest.cs" \
'namespace SGDS.Shared.Features.PocheSang.Requests;

using SGDS.Shared.ValueObjects;

public class CreatePocheSangRequest
{
    public Guid DonDeSangId { get; set; }
    public string NumeroPoche { get; set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
}'

create_file "$BASE_DIR/PocheSang/Requests/UpdatePocheSangStatutRequest.cs" \
'namespace SGDS.Shared.Features.PocheSang.Requests;

using SGDS.Shared.ValueObjects;

public class UpdatePocheSangStatutRequest
{
    public StatutPoche Statut { get; set; } = StatutPoche.EnStock;
}'

# ==========================================
# 3. PRODUIT SANGUIN (Lecture / Filtres)
# ==========================================
echo "📦 Génération : ProduitSanguin"

create_file "$BASE_DIR/ProduitSanguin/DTOs/ProduitSanguinDto.cs" \
'namespace SGDS.Shared.Features.ProduitSanguin.DTOs;

using SGDS.Shared.ValueObjects;

public class ProduitSanguinDto
{
    public Guid Id { get; set; }
    public Guid PocheSangId { get; set; }
    public string CodeProduit { get; set; } = string.Empty;
    public TypeProduitSanguin TypeProduit { get; set; } = TypeProduitSanguin.GlobuleRouge;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public DateTime DatePreparation { get; set; }
    public DateTime DateExpiration { get; set; }
    public bool EstPerime { get; set; }
    public DateTime DateCreation { get; set; }
}'

echo "✅ Script d'automatisation terminé ! L'ensemble de la couche Partagée est prête."
