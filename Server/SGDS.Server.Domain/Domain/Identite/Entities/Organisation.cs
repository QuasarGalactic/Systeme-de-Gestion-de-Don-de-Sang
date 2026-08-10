
namespace SGDS.Server.Domain.Identite.Entities;

using System;
using SGDS.Shared.ValueObjects;

public class Organisation : Partenaire
{
    public string NomOrganisation { get; private set; } = string.Empty;
    public TypeOrganisation TypeOrganisation { get; private set; } = null!;
    public string Nif { get; private set; } = string.Empty;
    public string? Sigle { get; private set; }
    public string NomResponsable { get; private set; } = string.Empty;

    // Constructeur privé requis par EF Core
    private Organisation() : base() { }

    /// <summary>
    /// Factory Method pour instancier un Partenaire de type Organisation.
    /// </summary>
    public static Organisation Creer(
        string nomOrganisation,
        TypeOrganisation typeOrganisation,
        string nif,
        string? sigle,
        string nomResponsable,
        string telephone,
        string email,
        string adresse,
        string auteur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nomOrganisation, nameof(nomOrganisation));
        ArgumentNullException.ThrowIfNull(typeOrganisation, nameof(typeOrganisation));

        var organisation = new Organisation
        {
            TypePartenaire = TypePartenaire.Organisation,
            NomOrganisation = nomOrganisation.Trim(),
            TypeOrganisation = typeOrganisation,
            Nif = nif?.Trim() ?? string.Empty,
            Sigle = string.IsNullOrWhiteSpace(sigle) ? null : sigle.Trim().ToUpperInvariant(),
            NomResponsable = nomResponsable?.Trim() ?? string.Empty,
            Telephone = telephone?.Trim() ?? string.Empty,
            Email = email?.Trim() ?? string.Empty,
            Adresse = adresse?.Trim() ?? string.Empty,
            EstActif = true
        };

        organisation.DefinirAuteurCreation(auteur);
        return organisation;
    }

    /// <summary>
    /// Met à jour l'ensemble des informations de l'organisation.
    /// </summary>
    public void ModifierInformationsOrganisation(
        string nomOrganisation,
        TypeOrganisation typeOrganisation,
        string nif,
        string? sigle,
        string nomResponsable,
        string telephone,
        string email,
        string adresse,
        string auteur)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(nomOrganisation, nameof(nomOrganisation));
        ArgumentNullException.ThrowIfNull(typeOrganisation, nameof(typeOrganisation));

        NomOrganisation = nomOrganisation.Trim();
        TypeOrganisation = typeOrganisation;
        Nif = nif?.Trim() ?? string.Empty;
        Sigle = string.IsNullOrWhiteSpace(sigle) ? null : sigle.Trim().ToUpperInvariant();
        NomResponsable = nomResponsable?.Trim() ?? string.Empty;
        Telephone = telephone?.Trim() ?? string.Empty;
        Email = email?.Trim() ?? string.Empty;
        Adresse = adresse?.Trim() ?? string.Empty;

        EnregistrerModification(auteur);
    }
}