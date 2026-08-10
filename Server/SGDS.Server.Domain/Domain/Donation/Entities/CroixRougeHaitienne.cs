
namespace SGDS.Server.Domain.Donation.Entities;

using System;
using System.Collections.Generic;
using System.Linq;
using SGDS.Server.Domain.Common.Entities;
using SGDS.Server.Domain.Prelevement.Entities;
using SGDS.Shared.ValueObjects;

public sealed class CroixRougeHaitienne : BaseEntity
{
    public string NomSite { get; private set; } = string.Empty;
    public string CodeCentre { get; private set; } = string.Empty;
    public string Departement { get; private set; } = string.Empty;
    public bool EstActif { get; private set; } = true;

    // Composition : Collection privée encapsulée
    private readonly List<CentrePrelevement> _centresPrelevement = new();
    public IReadOnlyCollection<CentrePrelevement> CentresPrelevement => _centresPrelevement.AsReadOnly();

    // Constructeur privé pour EF Core
    private CroixRougeHaitienne() { }

    // Constructeur principal
    public CroixRougeHaitienne(Guid id, string nomSite, string codeCentre, string departement)
    {
        Id = id;
        NomSite = string.IsNullOrWhiteSpace(nomSite) 
            ? throw new ArgumentException("Le nom du site est requis.", nameof(nomSite)) 
            : nomSite;
        CodeCentre = string.IsNullOrWhiteSpace(codeCentre) 
            ? throw new ArgumentException("Le code centre est requis.", nameof(codeCentre)) 
            : codeCentre;
        Departement = string.IsNullOrWhiteSpace(departement) 
            ? throw new ArgumentException("Le département est requis.", nameof(departement)) 
            : departement;
        EstActif = true;
    }

    #region Méthodes Métier (Composition)

    /// <summary>
    /// Crée et ajoute un nouveau centre de transfusion directement rattaché à ce site (Composition).
    /// </summary>
    public CentrePrelevement AjouterCentrePrelevement(
        string nomCentrePrelevement, 
        CodeCentrePrelevement codeCentrePrelevement, 
        CoordonneesContact contact,
        TypeCentrePrelevement typeCentre)
    {
        var centre = new CentrePrelevement(
            Guid.NewGuid(),
            nomCentrePrelevement,
            codeCentrePrelevement,
            contact,
            typeCentre,
            Id);

        _centresPrelevement.Add(centre);
        return centre;
    }

    /// <summary>
    /// Supprime un centre de transfusion (suppression en cascade liée à la composition).
    /// </summary>
    public void RetirerCentrePrelevement(Guid centreId)
    {
        var centre = _centresPrelevement.FirstOrDefault(c => c.Id == centreId);
        if (centre != null)
        {
            _centresPrelevement.Remove(centre);
        }
    }

    public void Activer() => EstActif = true;
    public void Desactiver() => EstActif = false;

    #endregion
}