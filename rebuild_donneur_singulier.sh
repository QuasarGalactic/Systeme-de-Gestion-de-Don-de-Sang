#!/bin/bash

# 1. Création de l'énumération Genre manquante dans le Domaine
mkdir -p Server/SGDS.Server.Domain/Enums
cat << 'EOF' > Server/SGDS.Server.Domain/Enums/Genre.cs
namespace SGDS.Server.Domain.Enums;

public enum Genre
{
    Masculin,
    Feminin,
    Autre
}
EOF

# 2. Réécriture propre de Personne.cs avec les bons usings (Common et Enums)
cat << 'EOF' > Server/SGDS.Server.Domain/Entities/Personne.cs
using System;
using SGDS.Server.Domain.Common;
using SGDS.Server.Domain.Enums;

namespace SGDS.Server.Domain.Entities;

public class Personne : PartiePrenante
{
    public string Prenom { get; set; }
    public DateTime DateNaissance { get; set; }
    public string LieuNaissance { get; set; }
    public Genre Genre { get; set; } 
    public string CIN { get; set; } 
    public string NIF { get; set; }

    public Personne() { }

    public Personne(string nom, string prenom, string email, DateTime dateNaissance, string lieuNaissance, Genre genre, string cin, string nif)
    {
        Nom = nom;
        Prenom = prenom;
        Email = email;
        DateNaissance = dateNaissance;
        LieuNaissance = lieuNaissance;
        Genre = genre;
        CIN = cin;
        NIF = nif;
    }

    public void Update(string nom, string prenom, string email, string telephone, DateTime dateNaissance, string lieuNaissance, Genre genre, string cin, string nif)
    {
        Nom = nom;
        Email = email;
        Prenom = prenom;
        DateNaissance = dateNaissance;
        LieuNaissance = lieuNaissance;
        Genre = genre;
        CIN = cin;
        NIF = nif;
    }
}
EOF

# 3. Ajout du using manquant dans PersonneRole.cs pour qu'il trouve l'enum Genre
# On insère le using au début du fichier
sed -i '1s/^/using SGDS.Server.Domain.Enums;\n/' Server/SGDS.Server.Domain/Entities/PersonneRole.cs

echo "🚀 Tout est en place. Lancement du build final..."
dotnet build
