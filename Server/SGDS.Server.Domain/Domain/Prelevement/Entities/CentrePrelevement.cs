
namespace SGDS.Server.Domain.Prelevement.Entities;

using System;
using SGDS.Shared.ValueObjects;
using SGDS.Server.Domain.Common.Entities;
using SGDS.Server.Domain.Donation.Entities;

public sealed class CentrePrelevement : BaseEntity
{
    public string NomCentrePrelevement { get; private set; } = string.Empty;
    public CodeCentrePrelevement CodeCentrePrelevement { get; private set; } = null!;
    public CoordonneesContact Contact { get; private set; } = null!;
    public TypeCentrePrelevement TypeCentre { get; private set; } = null!;
    public bool EstActif { get; private set; } = true;

    // Composition 1:1 - Un et un seul Stock
    //public Stock Stock { get; private set; } = null!;

    // --- COMPOSITION : Clé étrangère et propriété de navigation vers le parent ---
    public Guid CroixRougeHaitienneId { get; private set; }
    public CroixRougeHaitienne CroixRougeHaitienne { get; private set; } = null!;

    // Constructeur privé pour EF Core
    private CentrePrelevement() { }

    // Constructeur principal avec la clé étrangère du parent
    public CentrePrelevement(
        Guid id, 
        string nomCentrePrelevement, 
        CodeCentrePrelevement codeCentrePrelevement, 
        CoordonneesContact contact,
        TypeCentrePrelevement typeCentre,
        Guid croixRougeHaitienneId)
    {
        Id = id;
        NomCentrePrelevement = string.IsNullOrWhiteSpace(nomCentrePrelevement) 
            ? throw new ArgumentException("Le nom du centre de transfusion est requis.", nameof(nomCentrePrelevement)) 
            : nomCentrePrelevement;
        CodeCentrePrelevement = codeCentrePrelevement ?? throw new ArgumentNullException(nameof(codeCentrePrelevement));
        Contact = contact ?? throw new ArgumentNullException(nameof(contact));
        TypeCentre = typeCentre ?? throw new ArgumentNullException(nameof(typeCentre));
        CroixRougeHaitienneId = croixRougeHaitienneId != Guid.Empty 
            ? croixRougeHaitienneId 
            : throw new ArgumentException("L'identifiant de la Croix-Rouge Haïtienne est requis.", nameof(croixRougeHaitienneId));

        // Initialisation automatique du Stock unique lors de la création du centre
        //Stock = new Stock(Guid.NewGuid());
        EstActif = true;
    }

    #region Méthodes Métier

    public void ModifierInformations(string nomCentrePrelevement, CoordonneesContact contact, TypeCentrePrelevement typeCentre)
    {
        if (string.IsNullOrWhiteSpace(nomCentrePrelevement))
        {
            throw new ArgumentException("Le nom du centre de transfusion ne peut pas être vide.", nameof(nomCentrePrelevement));
        }

        NomCentrePrelevement = nomCentrePrelevement;
        Contact = contact ?? throw new ArgumentNullException(nameof(contact));
        TypeCentre = typeCentre ?? throw new ArgumentNullException(nameof(typeCentre));
    }

    public void Activer() => EstActif = true;
    public void Desactiver() => EstActif = false;

    #endregion
}