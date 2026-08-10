#!/bin/bash

# Configuration du dossier racine pour les Features dans Shared
BASE_DIR="SGDS.Shared/Features"

echo "🚀 Génération des DTOs et Requests pour SGDS.Shared..."

# Fonction pour créer un fichier avec du contenu
create_file() {
    local filepath=$1
    local content=$2
    mkdir -p "$(dirname "$filepath")"
    echo "$content" > "$filepath"
    echo "  [+] Créé : $filepath"
}

# ==========================================
# 1. PARTENAIRE (Incorpore TypePartenaire)
# ==========================================
echo "📦 Génération : Partenaire"

create_file "$BASE_DIR/Partenaire/DTOs/PartenaireDto.cs" \
'namespace SGDS.Shared.Features.Partenaire.DTOs;

using SGDS.Shared.ValueObjects;

public class PartenaireDto
{
    public Guid Id { get; set; }
    public TypePartenaire Type { get; set; } = TypePartenaire.Personne;
    public string Telephone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
    public DateTime DateCreation { get; set; }
}'

create_file "$BASE_DIR/Partenaire/Requests/CreatePartenaireRequest.cs" \
'namespace SGDS.Shared.Features.Partenaire.Requests;

using SGDS.Shared.ValueObjects;

public class CreatePartenaireRequest
{
    public TypePartenaire Type { get; set; } = TypePartenaire.Personne;
    public string Telephone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
}'

create_file "$BASE_DIR/Partenaire/Requests/UpdatePartenaireRequest.cs" \
'namespace SGDS.Shared.Features.Partenaire.Requests;

using SGDS.Shared.ValueObjects;

public class UpdatePartenaireRequest
{
    public string Telephone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Adresse { get; set; } = string.Empty;
}'

# ==========================================
# 2. PERSONNE (Incorpore Genre & GroupeSanguin)
# ==========================================
echo "📦 Génération : Personne"

create_file "$BASE_DIR/Personne/DTOs/PersonneDto.cs" \
'namespace SGDS.Shared.Features.Personne.DTOs;

using SGDS.Shared.Features.Partenaire.DTOs;
using SGDS.Shared.ValueObjects;

public class PersonneDto : PartenaireDto
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Cin { get; set; } = string.Empty;
    public string Nif { get; set; } = string.Empty;
    public Genre Genre { get; set; } = Genre.Masculin;
    public GroupeSanguin? GroupeSanguin { get; set; }
    public DateTime DateNaissance { get; set; }
    public string LieuNaissance { get; set; } = string.Empty;
}'

create_file "$BASE_DIR/Personne/Requests/CreatePersonneRequest.cs" \
'namespace SGDS.Shared.Features.Personne.Requests;

using SGDS.Shared.Features.Partenaire.Requests;
using SGDS.Shared.ValueObjects;

public class CreatePersonneRequest : CreatePartenaireRequest
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Cin { get; set; } = string.Empty;
    public string Nif { get; set; } = string.Empty;
    public Genre Genre { get; set; } = Genre.Masculin;
    public GroupeSanguin? GroupeSanguin { get; set; }
    public DateTime DateNaissance { get; set; }
    public string LieuNaissance { get; set; } = string.Empty;
}'

create_file "$BASE_DIR/Personne/Requests/UpdatePersonneRequest.cs" \
'namespace SGDS.Shared.Features.Personne.Requests;

using SGDS.Shared.Features.Partenaire.Requests;
using SGDS.Shared.ValueObjects;

public class UpdatePersonneRequest : UpdatePartenaireRequest
{
    public string Nom { get; set; } = string.Empty;
    public string Prenom { get; set; } = string.Empty;
    public string Cin { get; set; } = string.Empty;
    public string Nif { get; set; } = string.Empty;
    public Genre Genre { get; set; } = Genre.Masculin;
    public GroupeSanguin? GroupeSanguin { get; set; }
    public DateTime DateNaissance { get; set; }
    public string LieuNaissance { get; set; } = string.Empty;
}'

# ==========================================
# 3. ORGANISATION
# ==========================================
echo "📦 Génération : Organisation"

create_file "$BASE_DIR/Organisation/DTOs/OrganisationDto.cs" \
'namespace SGDS.Shared.Features.Organisation.DTOs;

using SGDS.Shared.Features.Partenaire.DTOs;

public class OrganisationDto : PartenaireDto
{
    public string NomOrganisation { get; set; } = string.Empty;
    public string Sigle { get; set; } = string.Empty;
    public string NumeroLicence { get; set; } = string.Empty;
    public string TypeOrganisation { get; set; } = string.Empty;
}'

create_file "$BASE_DIR/Organisation/Requests/CreateOrganisationRequest.cs" \
'namespace SGDS.Shared.Features.Organisation.Requests;

using SGDS.Shared.Features.Partenaire.Requests;

public class CreateOrganisationRequest : CreatePartenaireRequest
{
    public string NomOrganisation { get; set; } = string.Empty;
    public string Sigle { get; set; } = string.Empty;
    public string NumeroLicence { get; set; } = string.Empty;
    public string TypeOrganisation { get; set; } = string.Empty;
}'

create_file "$BASE_DIR/Organisation/Requests/UpdateOrganisationRequest.cs" \
'namespace SGDS.Shared.Features.Organisation.Requests;

using SGDS.Shared.Features.Partenaire.Requests;

public class UpdateOrganisationRequest : UpdatePartenaireRequest
{
    public string NomOrganisation { get; set; } = string.Empty;
    public string Sigle { get; set; } = string.Empty;
    public string NumeroLicence { get; set; } = string.Empty;
    public string TypeOrganisation { get; set; } = string.Empty;
}'

# ==========================================
# 4. DONNEUR
# ==========================================
echo "📦 Génération : Donneur"

create_file "$BASE_DIR/Donneur/DTOs/DonneurDto.cs" \
'namespace SGDS.Shared.Features.Donneur.DTOs;

using SGDS.Shared.ValueObjects;

public class DonneurDto
{
    public Guid Id { get; set; }
    public Guid PartenaireId { get; set; }
    public string CodeDonneur { get; set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public bool EstEligible { get; set; }
    public DateTime? DateDernierDon { get; set; }
    public int NombreDonsEffectues { get; set; }
}'

create_file "$BASE_DIR/Donneur/Requests/CreateDonneurRequest.cs" \
'namespace SGDS.Shared.Features.Donneur.Requests;

using SGDS.Shared.ValueObjects;

public class CreateDonneurRequest
{
    public Guid PartenaireId { get; set; }
    public string CodeDonneur { get; set; } = string.Empty;
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
}'

create_file "$BASE_DIR/Donneur/Requests/UpdateDonneurRequest.cs" \
'namespace SGDS.Shared.Features.Donneur.Requests;

using SGDS.Shared.ValueObjects;

public class UpdateDonneurRequest
{
    public bool EstEligible { get; set; }
    public GroupeSanguin GroupeSanguin { get; set; } = GroupeSanguin.OPos;
    public DateTime? DateDernierDon { get; set; }
}'

# ==========================================
# 5. DEMANDEUR
# ==========================================
echo "📦 Génération : Demandeur"

create_file "$BASE_DIR/Demandeur/DTOs/DemandeurDto.cs" \
'namespace SGDS.Shared.Features.Demandeur.DTOs;

public class DemandeurDto
{
    public Guid Id { get; set; }
    public Guid PartenaireId { get; set; }
    public string CodeDemandeur { get; set; } = string.Empty;
    public string ServiceMedical { get; set; } = string.Empty;
    public bool EstActif { get; set; }
}'

create_file "$BASE_DIR/Demandeur/Requests/CreateDemandeurRequest.cs" \
'namespace SGDS.Shared.Features.Demandeur.Requests;

public class CreateDemandeurRequest
{
    public Guid PartenaireId { get; set; }
    public string CodeDemandeur { get; set; } = string.Empty;
    public string ServiceMedical { get; set; } = string.Empty;
}'

create_file "$BASE_DIR/Demandeur/Requests/UpdateDemandeurRequest.cs" \
'namespace SGDS.Shared.Features.Demandeur.Requests;

public class UpdateDemandeurRequest
{
    public string ServiceMedical { get; set; } = string.Empty;
    public bool EstActif { get; set; }
}'

echo "✅ Génération terminée avec succès !"
