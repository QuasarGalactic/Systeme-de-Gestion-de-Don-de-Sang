
namespace SGDS.Server.Domain.Identite.Entities;

using System;
using SGDS.Shared.ValueObjects;

public class Personne : Partenaire
{
    public string Nom { get; protected set; } = string.Empty;
    public string Prenom { get; protected set; } = string.Empty;
    public string Cin { get; protected set; } = string.Empty;
    public string Nif { get; protected set; } = string.Empty;
    public Genre Genre { get; protected set; } = Genre.Masculin;
    public GroupeSanguin? GroupeSanguin { get; protected set; }
    public DateTime DateNaissance { get; protected set; }
    public string LieuNaissance { get; protected set; } = string.Empty;

    // Constructeur privé requis par EF Core
    protected Personne() : base() { }

    /// <summary>
    /// Factory Method pour instancier un Partenaire de type Personne.
    /// </summary>
    
    public static Personne Creer(
        string nom,
        string prenom,
        string cin,
        string nif,
        Genre genreCode,
        GroupeSanguin? groupeSanguinCode,
        DateTime dateNaissance,
        string lieuNaissance,
        string auteur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom, nameof(nom));
        ArgumentException.ThrowIfNullOrWhiteSpace(prenom, nameof(prenom));

        if (dateNaissance > DateTime.UtcNow)
        {
            throw new ArgumentException("La date de naissance ne peut pas être dans le futur.", nameof(dateNaissance));
        }

        var personne = new Personne
        {
            TypePartenaire = TypePartenaire.Personne,
            Nom = nom.Trim(),
            Prenom = prenom.Trim(),
            Cin = cin?.Trim() ?? string.Empty,
            Nif = nif?.Trim() ?? string.Empty,
            Genre = genreCode ?? Genre.Masculin, // Affectation directe
            GroupeSanguin = groupeSanguinCode,
            DateNaissance = dateNaissance,
            LieuNaissance = lieuNaissance?.Trim() ?? string.Empty,
        };

        personne.DefinirAuteurCreation(auteur);
        return personne;
    }

    /*
    /// <summary>
    /// Met à jour les informations personnelles et de contact de la personne.
    /// </summary>
    public void ModifierInformationsPersonnelles(
        string nom,
        string prenom,
        string cin,
        string nif,
        string genreCode,
        string lieuNaissance,
        string telephone,
        string email,
        string adresse,
        string auteur,
        string? groupeSanguinCode = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nom, nameof(nom));
        ArgumentException.ThrowIfNullOrWhiteSpace(prenom, nameof(prenom));

        Nom = nom.Trim();
        Prenom = prenom.Trim();
        Cin = cin?.Trim() ?? string.Empty;
        Nif = nif?.Trim() ?? string.Empty;
        Genre = string.IsNullOrWhiteSpace(genreCode) ? Genre.Masculin : Genre.FromString(genreCode);
        GroupeSanguin = string.IsNullOrWhiteSpace(groupeSanguinCode) ? null : GroupeSanguin.FromCode(groupeSanguinCode);
        LieuNaissance = lieuNaissance?.Trim() ?? string.Empty;
        Telephone = telephone?.Trim() ?? string.Empty;
        Email = email?.Trim() ?? string.Empty;
        Adresse = adresse?.Trim() ?? string.Empty;

        EnregistrerModification(auteur);
    }

    /// <summary>
    /// Permet de définir ou mettre à jour le groupe sanguin après validation médicale.
    /// </summary>
    public void DefinirGroupeSanguin(GroupeSanguin groupeSanguin, string auteur)
    {
        GroupeSanguin = groupeSanguin ?? throw new ArgumentNullException(nameof(groupeSanguin));
        EnregistrerModification(auteur);
    }
    */
}