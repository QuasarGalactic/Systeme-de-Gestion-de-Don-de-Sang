

/*
namespace SGDS.Server.Domain.Identite.Entities;

using System;
using SGDS.Shared.ValueObjects;
using System.Collections.Generic;
using SGDS.Server.Domain.Common.Entities;

public sealed class Receveur : Personne
{
    // --- ATTRIBUTS CLINIQUES ---
    public GroupeSanguin GroupeSanguin { get; private set; }
    public string Pathologie { get; private set; } = string.Empty;
    public string ServiceHospitalier { get; private set; } = string.Empty;
    
    // --- TRANSACTIONS ---
    private readonly List<Transfusion> _historiqueTransfusions = new();
    public IReadOnlyCollection<Transfusion> HistoriqueTransfusions => _historiqueTransfusions.AsReadOnly();

    // Constructeur : appelle le constructeur de la classe abstraite 'Personne'
    public Receveur(
        string nom, 
        string prenom, 
        string email, 
        string telephone, 
        DateTime dateNaissance, 
        string lieuNaissance, 
        Genre genre, 
        string cin, 
        string nif,
        string groupeSanguinCode,
        string pathologie) 
        : base(nom, prenom, email, telephone, dateNaissance, lieuNaissance, genre, cin, nif)
    {
        GroupeSanguin = new GroupeSanguin(groupeSanguinCode);
        Pathologie = pathologie.Trim();
    }

    // --- MÉTHODES MÉTIER ---

    public void MettreAJourPathologie(string nouvellePathologie)
    {
        Pathologie = nouvellePathologie.Trim();
    }

    public void EnregistrerTransfusion(Transfusion nouvelleTransfusion)
    {
        if (nouvelleTransfusion == null) 
            throw new ArgumentNullException(nameof(nouvelleTransfusion));
        
        // Vérification de compatibilité simple (optionnel selon votre logique)
        if (nouvelleTransfusion.GroupeSanguinDonneur != GroupeSanguin)
        {
            // Logique de validation ou avertissement
        }

        _historiqueTransfusions.Add(nouvelleTransfusion);
    }
}*/